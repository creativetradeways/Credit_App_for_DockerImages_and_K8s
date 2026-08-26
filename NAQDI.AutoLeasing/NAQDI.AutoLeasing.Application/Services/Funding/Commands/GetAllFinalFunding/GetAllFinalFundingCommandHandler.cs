using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Application.Calculators;
using CREDIT.Application.Calculators.AbdullaCalculator;
using CREDIT.Application.Calculators.AbdullaCalculator.Offer;
using CREDIT.Application.Calculators.CreditAssessment.Queries.CheckFinalUserElegibilityForProvider;
using CREDIT.Application.Calculators.CreditAssessment.Queries.CheckUserElegibilityAgainstRac;
using CREDIT.Application.Calculators.SahlCalculator;
using CREDIT.Application.DTO.Dto.CreditAssessment.Output;
using CREDIT.Application.DTO.Dto.Funding.Input;
using CREDIT.Application.DTO.Dto.Funding.Output;
using CREDIT.Application.DTO.Dto.Inquiry.Output;
using CREDIT.Application.DTO.Dto.Providers.Output;
using CREDIT.Auth.Infrastructure.Migrations;
using CREDIT.AutoLeasing.Application.Services.FileServic.Commands.GetFile;
using CREDIT.AutoLeasing.Application.Services.UseCases;
using CREDIT.Core;
using CREDIT.Core.Dto.Integraion.Funding;
using CREDIT.Core.Entities.CREDIT.Vehicle;
using CREDIT.Core.Entities.Funding;
using CREDIT.Core.Entities.Inquiry;
using CREDIT.Core.Entities.Lookups;
using CREDIT.Core.Entities.Providers;
using CREDIT.Core.Entities.Users;
using CREDIT.Core.Enum;
using CREDIT.Core.Global;
using CREDIT.Core.Helpers;
using CREDIT.Core.Inegration.Funding;
using CREDIT.Core.UnitOfWork;
using CREDIT.Infrastructure.File.UploadFileByte;
using CREDIT.Infrastructure.Resources;
using CREDIT.Integration.Application.Services;
using CREDIT.Integration.Application.Services.Interfaces;
using CREDIT.Integration.Core.Dto.IDto;
using CREDIT.Integration.Core.Dto.Integeration.Dakhlee;
using CREDIT.Integration.Core.Dto.Integeration.Dakhlee.Input;
using CREDIT.Integration.Core.Dto.Integeration.Dakhlee.OutPut;
using CREDIT.Integration.Core.Dto.Integeration.Simah.InPut;
using CREDIT.Integration.Core.Dto.Integeration.Simah.OutPut;
using CREDIT.Integration.Core.Dto.Integeration.Yakeen.OutPut;
using CREDIT.Integration.Core.Entities.Integeration.Dakhlee;
using CREDIT.Integration.Core.Entities.Integeration.Simah;
using MediatR;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using Serilog;

namespace CREDIT.AutoLeasing.Application.Services.Funding.Commands.GetFunding
{
    public class GetAllFinalFundingCommandHandler : IRequestHandler<GetAllFinalFundingCommand>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IYakeenService _yakeenService;
        private readonly IFundingProviderFactory _fundingProviderFactory;
        private readonly IUtilities _utilities;
        private readonly GlobalInfo _globalInfo;
        private readonly IDakhleeService _dakhleeService; 
        private readonly ISimahService _simahService;
        private readonly AppSettingsConfiguration _settings;
        private readonly IMediator _mediator;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private static readonly SemaphoreSlim _dbLock = new(1, 1);
        public GetAllFinalFundingCommandHandler(
            IUnitOfWork unitOfWork,
            IYakeenService yakeenService,
            IFundingProviderFactory fundingProviderFactory,
            IUtilities utilities,
            GlobalInfo globalInfo,
            IDakhleeService dakhleeService,
            ISimahService simahService,
            AppSettingsConfiguration settings,
           IMediator mediator
,
           IHttpContextAccessor httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _yakeenService = yakeenService;
            _fundingProviderFactory = fundingProviderFactory;
            _utilities = utilities;
            _globalInfo = globalInfo;
            _dakhleeService = dakhleeService;
            _simahService = simahService;
            _settings = settings;
            _mediator = mediator;
            _httpContextAccessor = httpContextAccessor;
        }
        public async Task Handle(GetAllFinalFundingCommand request, CancellationToken token)
        {
            Log.Information("request:" + JsonConvert.SerializeObject(request));
            _httpContextAccessor.HttpContext.Response.ContentType = "text/event-stream";

            var output = new List<GetAllFinalFundingOutputDto>();

            User user = await _unitOfWork.User.GetFirstOrDefault(request.input.ClientId, token);
            if (user is null)
                throw new AppException(ExceptionEnum.UserNotFound);

            InquiryRequest inquiry = await _unitOfWork.InquiryRequest.GetFirstOrDefault(request.input.ExternalId, request.input.ClientId, Constants.ProductTypeId, token);
            if (inquiry == null)
                throw new AppException(ExceptionEnum.InquiryNotFound);

            var initialOffer = await _unitOfWork.FundingResponse.
                FindFirstAsync(x => x.ExternalId == request.input.ExternalId && x.ProviderId == request.input.InitialProviderId && x.IsInititalFunding == true && x.ProductTypeId == Constants.ProductTypeId, token);
            if (initialOffer == null)
                throw new AppException(ExceptionEnum.InitialFundingNotFound);


            var yakeenUser = await _yakeenService.SaudiOrNonSaudiByNin(inquiry.ClientId, inquiry.ClientDateOfBirth, token);
            if (yakeenUser.ErrorCode != BaseOutput<YakeenSaudiOrNonSauidiByNinOutPutDTO>.ErrorCodes.Success)
                throw new CREDIT.Auth.Core.Global.AppException(CREDIT.Auth.Core.Enum.AuthExceptionEnum.YakeenClientNotFound);

            VehicleDetail CarDetails = null;
            if (request.input.SelectedVehicleId.HasValue)//todo:// SelectedVehicleId is null            
                CarDetails = await _unitOfWork.VehicleDetail.GetVehicleDetailByRequestId(request.input.SelectedVehicleId.Value, token);            

            SimahClient simahClient = await GetSimahDetails(user, inquiry, token);
            BaseOutput<DakhleeClient> dakhleeClient = await GetDakhleeClientDetails(user, inquiry, simahClient, token);
            await SaveDakhleeClientIdOnUser(user, dakhleeClient, token);

            List<Provider> providers = await _unitOfWork.Provider.GetAllAsync(token);
            providers = providers.Where(x => x.IsDeleted == false && x.IsActive).ToList();

            //put selected provider for initial offer at begining
            var selectedProvider = providers.Find(x => x.Id == initialOffer.ProviderId);
            if (selectedProvider != null)
            {
                providers.Remove(selectedProvider);
                providers.Insert(0, selectedProvider);
            }

            var tasks = providers.Select(provider => GetQuotation(request, user, inquiry, CarDetails, simahClient, dakhleeClient, provider, token)).ToList();

            int counter = 0;
            bool hasValidQuotation = false;
            while (tasks.Any())
            {
                var completedTask = await Task.WhenAny(tasks);
                tasks.Remove(completedTask);
                var result = await completedTask;

                if (result == null || result.statusCode == StatusCodeEnum.Failure || result.amountFinancing <= 0 || result.providerId <= 0)
                    continue;

                hasValidQuotation = true;

                if (counter == 0 &&
                    initialOffer.MonthlyPayment == result.monthlyPayment &&
                    initialOffer.AmountFinancing == result.amountFinancing &&
                    initialOffer.TotalAmountFinancing == result.totalAmountFinancing &&
                    initialOffer.MaxLimitOfFinancing == result.maxLimitOfFinancing)
                {
                    result.finalEqualInitial = true;
                }

                await _httpContextAccessor.HttpContext.Response.WriteAsync($"data: ");
                await System.Text.Json.JsonSerializer.SerializeAsync(_httpContextAccessor.HttpContext.Response.Body, result);
                await _httpContextAccessor.HttpContext.Response.WriteAsync($"\n\n");
                await _httpContextAccessor.HttpContext.Response.Body.FlushAsync();

                if (result.finalEqualInitial)
                    break;

                counter++;
            }

            if (!hasValidQuotation)
            {
                var errorResponse = new
                {
                    errorMsg = ResourcesHepler.GetMessage("NoOfferAgainstCreditAssessment"),
                    errorNo = 12
                };

                await _httpContextAccessor.HttpContext.Response.WriteAsync("data: ");
                await System.Text.Json.JsonSerializer.SerializeAsync(
                    _httpContextAccessor.HttpContext.Response.Body,
                    errorResponse);

                await _httpContextAccessor.HttpContext.Response.WriteAsync("\n\n");
                await _httpContextAccessor.HttpContext.Response.Body.FlushAsync();
            }

            await _httpContextAccessor.HttpContext.Response.CompleteAsync();
        }

        private async Task<GetAllFinalFundingOutputDto> GetQuotation(GetAllFinalFundingCommand request, User user, InquiryRequest inquiry, VehicleDetail CarDetails, SimahClient simahClient, BaseOutput<DakhleeClient> dakhleeClient, Provider provider, CancellationToken token)
        {
            try
            {
                await _dbLock.WaitAsync(token);

                var output = new GetAllFinalFundingOutputDto();
                FundingResponseDto result = null;

                FundingRequest fundingRequest = await SaveFundingRequestEntity(request.input, inquiry, Constants.ProductTypeId, simahClient.Id, dakhleeClient.Result.Id, token);
                //await FillRequestAttachment(inquiry, provider, requestModel, token);
                string referenceId = _utilities.GetNewReferenceId();
                FundingRequestDto requestModel = FillFundingRequestModel(inquiry, CarDetails, referenceId, token);

                if (provider.ProviderTypeId == (int)ProviderTypeEnum.Integration)
                {
                    var fundingProvider = _fundingProviderFactory.Create(provider);
                    if (fundingProvider == null)
                    {
                        output.statusCode = StatusCodeEnum.Failure;
                        return output;
                        //throw new AppException(ExceptionEnum.ProviderNotFound);
                    }

                    result = fundingProvider.GetFunding(requestModel, user?.Id, GlobalInfo.Channel, request.input.ExternalId, ProductTypeEnum.AutoLeasing, token).Result;
                    if (result == null || result.StatusCode != StatusCodeEnum.Success)
                    {
                        output.statusCode = StatusCodeEnum.Failure;
                        return output;
                    }

                    output = PrepareOutput(request.input, inquiry, provider, CarDetails, referenceId, result, fundingRequest);

                }
                else if (provider.ProviderTypeId == (int)ProviderTypeEnum.Dashboard)
                {
                    List<CreditAssessmentProvidersOutputDto> lst_matchedCreditAssessments =
                        await _mediator.Send(new CheckFinalUserElegibilityForProviderQuery(
                            provider.Id, user.Id, inquiry.ProductTypeId, inquiry.ExternalId, fundingRequest.Id), token);

                    //if (lst_matchedCreditAssessments == null || lst_matchedCreditAssessments.Count < 1 || lst_matchedCreditAssessments.Any(item => item.IsEligible == false))
                    if (lst_matchedCreditAssessments == null || lst_matchedCreditAssessments.Count < 1 || !lst_matchedCreditAssessments.Any(item => item.IsEligible == true))
                    {
                        output.referenceId = referenceId;
                        output.statusCode = StatusCodeEnum.Failure;
                        //throw new AppException(ExceptionEnum.CreditAssessmentFailed);
                        return output;
                    }

                    // RAC Evaluation Check (after Credit Assessment)
                    DakhleeResponseModel dakhleResult = Mapper.MapperObject.Mapper.Map<DakhleeResponseModel>(dakhleeClient.Result);
                    var yakeenUserResult = await _yakeenService.SaudiOrNonSaudiByNin(user.ClientId, inquiry.ClientDateOfBirth, token);
                    if (yakeenUserResult.ErrorCode == BaseOutput<YakeenSaudiOrNonSauidiByNinOutPutDTO>.ErrorCodes.Success)
                    {
                        var racEvaluationResult = await _mediator.Send(new CheckUserElegibilityAgainstRacQuery(
                            provider.Id, user.Id, inquiry.ProductTypeId, inquiry.ExternalId, fundingRequest.Id,
                            simahClient, dakhleResult, yakeenUserResult.Result, inquiry), token);

                        if (racEvaluationResult == null || !racEvaluationResult.IsEligible)
                        {
                            output.referenceId = referenceId;
                            output.statusCode = StatusCodeEnum.Failure;
                            return output; // Provider excluded from results - user doesn't meet RAC criteria
                        }
                    }

                    // var calculatorSettings = await _unitOfWork.CalculatorSettings.GetByProviderIdByJobSectorId(provider.Id, (long)(inquiry.JobSectorCode ?? 0), token);
                    var calculatorSettings = await _unitOfWork.CalculatorSettings.GetCalculatorSettingsRecordByAllFactors(provider.Id, (long)inquiry.JobSectorCode, inquiry.BasicMonthlySalary + inquiry.HousingAllowance + inquiry.TransportationAllowance + inquiry.OtherAllowance,user.ClientTypeId, (long?)inquiry.MilitaryRankCode, token);
                    decimal flatRate = calculatorSettings?.Al_FlatRate ?? 0;

                    result = ProvidersCalc.DashboardProviderSelectionForFunding(inquiry, provider, simahClient, result, dakhleResult, flatRate);
                    output = PrepareOutput4DashboardProvider(inquiry, provider, referenceId, result);
                }

                FundingResponse fundingResponse = await SaveFundingResponse(provider, fundingRequest, referenceId, result, Constants.ProductTypeId, token);
                if (fundingResponse.Id < 1)
                    throw new AppException(ExceptionEnum.FailedToSavefundingResponse);
                var updatedRow = _unitOfWork.FundingResponse.UpdateFundingResponsePaymentStatus(referenceId, _globalInfo.UserId, false, token);
                return output;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return null;
            }
            finally
            {
                _dbLock.Release();
            }
        }

        private GetAllFinalFundingOutputDto PrepareOutput4DashboardProvider(InquiryRequest inquiry, Provider provider, string referenceId,
                FundingResponseDto result)
        {
            GetAllFinalFundingOutputDto output = Mapper.MapperObject.Mapper.Map<GetAllFinalFundingOutputDto>(result);
            output.referenceId = referenceId; //for testing only 
            output.amountFinancing = result.AmountFinancing;
            output.maxLimitOfFinancing = result.MaxLimitOfFinancing;
            output.monthlyPayment = result.MonthlyPayment;
            output.loanStartDate = result.LoanStartDate;
            output.loanEndDate = result.LoanEndDate;
            output.annualInterest = result.AnnualInterest;
            output.quotationNo = result.QuotationNo;
            output.key = provider.Key;
            output.statusCode = StatusCodeEnum.Success;

            output.provider = Mapper.MapperObject.Mapper.Map<GetProviderListOutputSmallDto>(provider);
            output.providerId = provider.Id;
            output.isInitialOffer = false;
            return output;
        }

        private async Task<FundingRequest> SaveFundingRequestEntity(GetFundingInputDto input, InquiryRequest inquiry, int ProductTypeId, long simahClientId, long dakhleeId, CancellationToken token)
        {
            var fundingRequest = await _unitOfWork.FundingRequest.GetFirstOrDefault(input.ExternalId, input.ClientId, ProductTypeId, token);
            if (fundingRequest == null)
            {
                fundingRequest = Mapper.MapperObject.Mapper.Map<FundingRequest>(input);
                fundingRequest.SetVehicleData(ProductTypeId, inquiry.Id, input.SelectedVehicleId, _globalInfo.UserId, _globalInfo.UserName, false);
                fundingRequest.IsInititalRequest = false;

                await _unitOfWork.FundingRequest.AddAsync(fundingRequest, token);

            }
            else
            {
                fundingRequest.SimahClientId = simahClientId;
                fundingRequest.DakhleeId = dakhleeId;
            }

            await _unitOfWork.CompleteAsync(token);
            if (fundingRequest.Id < 1)
            {
                throw new AppException(ExceptionEnum.RecordUpdateFailed);
            }

            return fundingRequest;
        }

        private FundingRequestDto FillFundingRequestModel(InquiryRequest inquiry, VehicleDetail CarDetails, string referenceId, CancellationToken token)
        {
            FundingRequestDto requestModel = Mapper.MapperObject.Mapper.Map<FundingRequestDto>(inquiry);
            requestModel.VehicleInformation = new VehicleInformationDTO();
            var quotationfile = inquiry.QuotationPdf;
            inquiry.QuotationPdf = null;
            Mapper.MapperObject.Mapper.Map(inquiry, requestModel, typeof(InquiryRequest), typeof(FundingRequestDto));
            inquiry.QuotationPdf = quotationfile;
            if (!string.IsNullOrEmpty(quotationfile))
            {
                requestModel.QuotationPDF = _mediator.Send(new GetFileQuery(_settings.AttachmentSettings.TempAttachment + "/" + quotationfile),token).Result;
            }

            if (!(CarDetails is null))
            {
                Mapper.MapperObject.Mapper.Map(CarDetails, requestModel.VehicleInformation, typeof(VehicleDetail), typeof(VehicleInformationDTO));
                requestModel.QuotationNo = CarDetails.SayarahResponse.QuotationNo;
            }
            requestModel.ReferenceId = referenceId;
            requestModel.ClientSalary = new ClientSalary();
            return requestModel;
        }

        private async Task<BaseOutput<DakhleeClient>> GetDakhleeClientDetails(User user, InquiryRequest inquiry, SimahClient simahClient, CancellationToken token)
        {
            // Use IsGovernment from Simah employer data, fallback to inquiry.JobSector if Simah doesn't have it
            bool isGovernment = simahClient?.IsGovernment ?? inquiry.JobSector?.IsGovernment ?? false;

            var dakhleeReqMdl = new Integration.Core.Dto.Integeration.Dakhlee.Input.DakhleeInputDTO
            {
                Nin = _globalInfo.ClientId,
                BirthDate = inquiry.ClientDateOfBirth,
                UserId = _globalInfo.UserId,
                IsGovernment = isGovernment
            };

            var dakhleeoutput = await _dakhleeService.GetDakhlee(dakhleeReqMdl, token);         

            return dakhleeoutput;
        }

        private async Task<SimahClient> GetSimahDetails(User user, InquiryRequest inquiry, CancellationToken token)
        {
            SimahClient SimahReport = null;

            var simahinput = new SimahInputDTO()
            {
                ClientDOB = inquiry?.ClientDateOfBirth,
                ClientId = inquiry?.ClientId,
                TotalMonthlyIncome = inquiry?.BasicMonthlySalary,
                UserId = _globalInfo.UserId,
                Amount = inquiry?.LoanAmount ?? 0,
                ProductType = 60 // VIN - Car Instalment Agreement
            };
            var SimahNewEntity = await _simahService.GetClientSimahReport(simahinput, token);
            if (SimahNewEntity != null)
            {
                SimahReport = SimahNewEntity?.Result;
                user.SimahReportId = (int)SimahNewEntity?.Result?.Id;
                await _unitOfWork.CompleteAsync(token);
            }

            if (SimahReport is null)
                throw new AppException(ExceptionEnum.SimahReportNotFound);

            return SimahReport;
        }

        private async Task SaveDakhleeClientIdOnUser(User user, BaseOutput<DakhleeClient> dakhleeoutput, CancellationToken token)
        {
            user.DakhleeClientId = dakhleeoutput.Result.Id;
            await _unitOfWork.CompleteAsync(token);
        }

        private async Task FillRequestAttachment(InquiryRequest inquiry, Provider provider, FundingRequestDto requestModel, CancellationToken token)
        {
            var requiredToUploadAttachments = await _unitOfWork.RequestedProviderAttachment.GetAllRequestedFiles((int)provider.Id, inquiry.ExternalId, token);
            if (requiredToUploadAttachments?.Count > 0)
            {
                requestModel.AttachmentToUploadByClient = new List<AttachmentDto>();

                requiredToUploadAttachments.ForEach(item =>
                {
                    requestModel.AttachmentToUploadByClient.Add(new AttachmentDto()
                    {
                        AttachmentCode = item.AttachmentCode.GetHashCode(),
                        AttachmentFile = _mediator.Send(new GetFileQuery(item.ActualPath), token).Result,
                        AttachmentNameAr = item.AttachmentNameAr,
                        AttachmentFileName = item.ActualFileName,
                        AttachmentNameEn = item.AttachmentNameEn,
                    });

                });
            }
        }

        private async Task<FundingResponse> SaveFundingResponse(Provider provider, FundingRequest fundingRequest, string referenceId, FundingResponseDto result, int ProductTypeId, CancellationToken token)
        {
            var fundingResponse = Mapper.MapperObject.Mapper.Map<FundingResponse>(result);
            fundingResponse.ReferenceId = referenceId;
            fundingResponse.ProviderId = provider.Id;
            fundingResponse.ProviderName = provider.Key;
            fundingResponse.FundingRequestId = fundingRequest.Id;
            fundingResponse.ExternalId = fundingRequest.ExternalId;
            fundingResponse.CreateUser = _globalInfo.UserId;
            fundingResponse.CreateUserName = _globalInfo.UserName;
            fundingResponse.CreateDate = DateTime.Now;
            fundingResponse.ProductTypeId = ProductTypeId;
            fundingResponse.IsInititalFunding = false;

            //fundingResponse.Attachmentfromfinanceprovider = new List<FundingResponseAttachment>();
            //if (result?.Attachmentfromfinanceprovider != null)
            //{
            //    foreach (var item in result?.Attachmentfromfinanceprovider)
            //    {
            //        var attach = new FundingResponseAttachment
            //        {
            //            AttachmentCode = item.AttachmentCode,
            //            CreateUser = _globalInfo.UserId,
            //            CreateDate = DateTime.Now,
            //            AttachmentType = FromAttachmentTypeEnum.FromProvider
            //        };
            //        attach.AttachmentName = "test";//todo: suspended for test, till staging works UploadfundingResponseFile(item);
            //        if (string.IsNullOrEmpty(attach.AttachmentName))
            //        {
            //            throw new AppException(ExceptionEnum.FailedToSavefundingResponse);
            //        }
            //        fundingResponse.Attachmentfromfinanceprovider.Add(attach);
            //    }
            //}

            //requested files to upload from client, but provider will send to naqdi files codes which provider needs.
            //if (fundingResponse?.AttachmentToUploadByClient?.Count > 0)
            //{
            //    fundingResponse.AttachmentToUploadByClient = new List<RequestedProviderAttachment>();
            //    foreach (var item in result.AttachmentToUploadByClient)
            //    {
            //        var attach = RequestedProviderAttachment.Create(Convert.ToInt32(fundingResponse.ProviderId), item.AttachmentCode.Value, _globalInfo.UserId,
            //            item.AttachmentNameAr, item.AttachmentNameEn, fundingResponse?.ExternalId, fundingResponse?.ReferenceId);

            //        fundingResponse.AttachmentToUploadByClient.Add(attach);
            //    }
            //}

            await _unitOfWork.FundingResponse.AddAsync(fundingResponse, token);
            await _unitOfWork.CompleteAsync(token);
            return fundingResponse;
        }

        private static GetAllFinalFundingOutputDto PrepareOutput(GetFundingInputDto input, InquiryRequest inquiry, Provider provider, 
            VehicleDetail CarDetails, string referenceId, FundingResponseDto fundingResponse, FundingRequest fundingRequest)
        {
            GetAllFinalFundingOutputDto output = Mapper.MapperObject.Mapper.Map<GetAllFinalFundingOutputDto>(fundingResponse);
            if (fundingRequest.SelectedVehicleId > 0)
            {
                output.vehicleDetail = Mapper.MapperObject.Mapper.Map<VehicleDetailOutputDto>(CarDetails);
            }
            else
            {
                output.vehicleDetail = new VehicleDetailOutputDto
                {
                    VehicleModelCode = inquiry.VehicleModelId.Value,
                    VehicleMakerCode = inquiry.VehicleMakerId.Value,
                    VehicleModelYear = inquiry.VehicleModelYear.Value,
                    VehicleValue = inquiry.VehicleValue,
                    StructureNo = inquiry.StructureNo,
                    QuotationPdf = inquiry.QuotationPdf
                };
            }
            output.vehicleDetail = Mapper.MapperObject.Mapper.Map<VehicleDetailOutputDto>(CarDetails);
            output.referenceId = referenceId;
            output.key = provider.Key;

            output.provider = Mapper.MapperObject.Mapper.Map<GetProviderListOutputSmallDto>(provider);
            output.providerId = provider.Id;
            output.isInitialOffer = false;

            return output;
        }

        private string UploadfundingResponseFile(AttachmentDto item)
        {
            if (item.AttachmentFile == null && item.AttachmentFileName != null)
            {
                using (MemoryStream ms = new MemoryStream())
                using (HttpClient client = new HttpClient())
                {
                    client.GetStreamAsync(item.AttachmentFileName).Result.CopyTo(ms);
                    item.AttachmentFile = ms.ToArray();
                }
            }
            if (item.AttachmentFile == null)
                return null;

            var attachName = _mediator.Send(new UploadFileByteCommand(item.AttachmentFile, item.AttachmentNameEn)).Result;
            return attachName;
        }

    }
}

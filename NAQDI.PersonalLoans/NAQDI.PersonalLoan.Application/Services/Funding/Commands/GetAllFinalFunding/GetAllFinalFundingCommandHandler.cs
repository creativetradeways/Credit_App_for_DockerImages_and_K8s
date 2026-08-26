using MediatR;
using CREDIT.Core.Dto.Integraion.Funding;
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
using CREDIT.Integration.Application.Services;
using CREDIT.Integration.Core.Dto.IDto;
using CREDIT.Integration.Core.Dto.Integeration.Simah.InPut;
using CREDIT.Integration.Core.Dto.Integeration.Yakeen.OutPut;
using CREDIT.Integration.Core.Entities.Integeration.Dakhlee;
using CREDIT.Integration.Core.Entities.Integeration.Simah;
using CREDIT.PersonalLoan.Application.Services.FileServic.Commands.GetFile;
using CREDIT.PersonalLoan.Application.Services.FileServic.Commands.UploadFile;
using CREDIT.PersonalLoan.Application.Services.UseCases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Infrastructure.File.UploadFileByte;
using CREDIT.Application.Calculators.SahlCalculator;
using CREDIT.Application.Calculators.CreditAssessment.Queries.CheckFinalUserElegibilityForProvider;
using CREDIT.Application.Calculators.CreditAssessment.Queries.CheckUserElegibilityAgainstRac;
using CREDIT.Integration.Core.Dto.Integeration.Dakhlee;
using Microsoft.Extensions.Options;
//using Newtonsoft.Json;
using System.Text.Json.Serialization;
using System.Text.Json;
using Newtonsoft.Json;
using CREDIT.Integration.Core.Dto.Integeration.Simah.OutPut;
using System.Globalization;
using CREDIT.Application.Calculators.AbdullaCalculator.Offer;
using CREDIT.Application.Calculators.AbdullaCalculator;
using CREDIT.Application.Calculators;
using CREDIT.Integration.Application.Services.Interfaces;
using CREDIT.Application.DTO.Dto.CreditAssessment.Output;
using CREDIT.Application.DTO.Dto.Funding.Input;
using CREDIT.Application.DTO.Dto.Funding.Output;
using CREDIT.Application.DTO.Dto.Providers.Output;
using CREDIT.Auth.Infrastructure.Migrations;
using Serilog;
using Microsoft.AspNetCore.Http;
using CREDIT.Integration.Infrastructure.Integration.Nafath;
using CREDIT.Infrastructure.Resources;

namespace CREDIT.PersonalLoan.Application.Services.Funding.Commands.GetFunding
{
    public class GetAllFinalFundingCommandHandler: IRequestHandler<GetAllFinalFundingCommand>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IYakeenService _yakeenService;
        private readonly IFundingProviderFactory _fundingProviderFactory;
        private readonly IUtilities _utilities;
        private readonly GlobalInfo _globalInfo;
        private readonly IDakhleeService _dakhleeService;
        private readonly IMediator _mediator;
        private readonly ISimahService _simahService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private static readonly SemaphoreSlim _dbLock = new(1, 1);

        public GetAllFinalFundingCommandHandler(
            IUnitOfWork unitOfWork,
            IYakeenService yakeenService,
            IFundingProviderFactory fundingProviderFactory,
            IUtilities utilities,
            GlobalInfo globalInfo,
            IDakhleeService dakhleeService,
            IMediator mediator,
            ISimahService simahService,
            IHttpContextAccessor httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _yakeenService = yakeenService;
            _fundingProviderFactory = fundingProviderFactory;
            _utilities = utilities;
            _globalInfo = globalInfo;
            _dakhleeService = dakhleeService;
            _mediator = mediator;
            _simahService = simahService;
            _httpContextAccessor = httpContextAccessor;
        }
        public async Task Handle(GetAllFinalFundingCommand request, CancellationToken token)
        {           
            _httpContextAccessor.HttpContext.Response.ContentType = "text/event-stream";

            var output = new List<GetAllFinalFundingOutputDto>();

            User user = await _unitOfWork.User.GetFirstOrDefault(request.input.ClientId, token);
            if (user == null)
                throw new AppException(ExceptionEnum.UserNotFound);

            var inquiry = await _unitOfWork.InquiryRequest.GetFirstOrDefault(request.input.ExternalId, request.input.ClientId, Constants.ProductTypeId, token);
            if (inquiry == null)
                throw new AppException(ExceptionEnum.InquiryNotFound);

            var initialOffer = await _unitOfWork.FundingResponse.
                FindFirstAsync(x => x.ExternalId == request.input.ExternalId && x.ProviderId == request.input.InitialProviderId && x.IsInititalFunding == true && x.ProductTypeId == Constants.ProductTypeId, token);
            if (initialOffer == null)
                throw new AppException(ExceptionEnum.InitialFundingNotFound);

            var yakeenClientOutput = await _yakeenService.SaudiOrNonSaudiByNin(user.ClientId, inquiry.ClientDateOfBirth, token);
            if (yakeenClientOutput.ErrorCode != BaseOutput<YakeenSaudiOrNonSauidiByNinOutPutDTO>.ErrorCodes.Success)
                throw new CREDIT.Auth.Core.Global.AppException(CREDIT.Auth.Core.Enum.AuthExceptionEnum.YakeenClientNotFound);

            SimahClient simahClient = await GetSimahDetails(user, inquiry, token);
            BaseOutput<DakhleeClient> dakhleeoutput = await GetDakhleeData(inquiry, simahClient, token);
            await SaveDakhleeClientIdOnUser(user, dakhleeoutput, token);


            List<Provider> providers = await _unitOfWork.Provider.GetAllAsync(token);
            providers = providers.Where(x => x.IsDeleted == false && x.IsActive).ToList();

            //put selected provider for initial offer at begining
            var selectedProvider = providers.Find(x => x.Id == initialOffer.ProviderId);
            if (selectedProvider != null)
            {
                providers.Remove(selectedProvider);
                providers.Insert(0, selectedProvider);
            }
            var tasks = providers.Select(provider =>  GetQuotation(request, user, inquiry, dakhleeoutput, simahClient, provider, token)).ToList();

            int counter = 0;
            bool hasValidQuotation = false;
            while (tasks.Any())
            {
                var completedTask = await Task.WhenAny(tasks);
                tasks.Remove(completedTask);
                var result = await completedTask;

                if (result == null || result.statusCode == StatusCodeEnum.Failure || result.amountFinancing <= 0 || result.providerId <= 0)
                {
                    Log.Warning("Final offer filtered out - ProviderId: {ProviderId}, StatusCode: {StatusCode}, AmountFinancing: {AmountFinancing}, ProviderIdValid: {ProviderIdValid}, IsNull: {IsNull}",
                        result?.providerId ?? 0,
                        result?.statusCode ?? StatusCodeEnum.Failure,
                        result?.amountFinancing ?? 0,
                        result?.providerId > 0,
                        result == null);
                    continue;
                }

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

        private async Task<GetAllFinalFundingOutputDto> GetQuotation(GetAllFinalFundingCommand request, User user, InquiryRequest inquiry, BaseOutput<DakhleeClient> dakhleeoutput, SimahClient simahClient, Provider provider, CancellationToken token)
        {
            try
            {
                await _dbLock.WaitAsync(token);
                FundingResponseDto fundingResponseDto = null;
                GetAllFinalFundingOutputDto output = new GetAllFinalFundingOutputDto();

                FundingRequest fundingRequest = await SaveFundingRequestEntity(request.input, inquiry, Constants.ProductTypeId, simahClient.Id, dakhleeoutput.Result.Id, token);
                string referenceId = _utilities.GetNewReferenceId();
                
              
             
                FundingRequestDto requestModel = await GenerateFundingRequestDto(user, inquiry, dakhleeoutput, referenceId, provider, token);

                if (provider.ProviderTypeId == (int)ProviderTypeEnum.Integration)
                {
                    var fundingProvider =   _fundingProviderFactory.Create(provider);
                    if (fundingProvider == null)
                    {
                        output.statusCode = StatusCodeEnum.Failure;
                        return output;
                        //throw new AppException(ExceptionEnum.ProviderNotFound);
                    }
                    requestModel.IBAN= request.input.IBAN;


                    fundingResponseDto = await fundingProvider.GetFunding(requestModel, user?.Id, GlobalInfo.Channel, request.input.ExternalId, ProductTypeEnum.PersonalLoan, token);
                    if (fundingResponseDto == null || fundingResponseDto.StatusCode != StatusCodeEnum.Success)
                    {
                        output.statusCode = StatusCodeEnum.Failure;
                        return output;
                    }

                    output = PrepareOutput4IntegrationProvider(provider, referenceId, fundingResponseDto);
                }
                else if (provider.ProviderTypeId == (int)ProviderTypeEnum.Dashboard)
                {
                   
                    List<CreditAssessmentProvidersOutputDto> lst_matchedCreditAssessments =
                        await _mediator.Send(new CheckFinalUserElegibilityForProviderQuery(
                            provider.Id, user.Id, inquiry.ProductTypeId, inquiry.ExternalId, fundingRequest.Id), token);

                    //if (lst_matchedCreditAssessments == null || lst_matchedCreditAssessments.Count < 1|| lst_matchedCreditAssessments.Any(item=> item.IsEligible==false))
                    if (lst_matchedCreditAssessments == null || lst_matchedCreditAssessments.Count < 1 || !lst_matchedCreditAssessments.Any(item => item.IsEligible == true))
                    {
                        Log.Warning("Credit Assessment failed for Dashboard provider - ProviderId: {ProviderId}, ProviderKey: {ProviderKey}, AssessmentsNull: {AssessmentsNull}, Count: {Count}, HasIneligible: {HasIneligible}, ExternalId: {ExternalId}",
                            provider.Id,
                            provider.Key,
                            lst_matchedCreditAssessments == null,
                            lst_matchedCreditAssessments?.Count ?? 0,
                            lst_matchedCreditAssessments?.Any(item => item.IsEligible == false) ?? false,
                            request.input.ExternalId);
                       
                        output.referenceId = referenceId;
                        output.statusCode = StatusCodeEnum.Failure;
                        throw new AppException(ExceptionEnum.CreditAssessmentFailed);
                        //  return output;
                     
                    }

                    // RAC Evaluation Check (after Credit Assessment)
                    DakhleeResponseModel dakhleResult = Mapper.MapperObject.Mapper.Map<DakhleeResponseModel>(dakhleeoutput.Result);
                    var yakeenUser = await _yakeenService.SaudiOrNonSaudiByNin(user.ClientId, inquiry.ClientDateOfBirth, token);
                    if (yakeenUser.ErrorCode == BaseOutput<YakeenSaudiOrNonSauidiByNinOutPutDTO>.ErrorCodes.Success)
                    {
                        var racEvaluationResult = await _mediator.Send(new CheckUserElegibilityAgainstRacQuery(
                            provider.Id, user.Id, inquiry.ProductTypeId, inquiry.ExternalId, fundingRequest.Id,
                            simahClient, dakhleResult, yakeenUser.Result, inquiry), token);

                        if (racEvaluationResult == null || !racEvaluationResult.IsEligible)
                        {
                            Log.Warning("RAC Evaluation failed for Dashboard provider - ProviderId: {ProviderId}, ProviderKey: {ProviderKey}, ResultNull: {ResultNull}, IsEligible: {IsEligible}, ExternalId: {ExternalId}, UserId: {UserId}",
                                provider.Id,
                                provider.Key,
                                racEvaluationResult == null,
                                racEvaluationResult?.IsEligible ?? false,
                                request.input.ExternalId,
                                user.Id);
                            
                            output.referenceId = referenceId;
                            output.statusCode = StatusCodeEnum.Failure;
                            return output; // Provider excluded from results - user doesn't meet RAC criteria
                        }
                    }

                    //var calculatorSettings = await _unitOfWork.CalculatorSettings.GetByProviderIdByJobSectorId(provider.Id, (long)(inquiry.JobSectorCode ?? 0), token);
                    var calculatorSettings = await _unitOfWork.CalculatorSettings.GetCalculatorSettingsRecordByAllFactors(provider.Id, (long)inquiry.JobSectorCode, inquiry.BasicMonthlySalary + inquiry.HousingAllowance + inquiry.TransportationAllowance + inquiry.OtherAllowance, user.ClientTypeId, (long?)inquiry.MilitaryRankCode, token);
                    decimal flatRate = calculatorSettings?.Pl_FlatRate ?? 0;

                    Log.Information("Dashboard calculation starting - ProviderId: {ProviderId}, FlatRate: {FlatRate}, JobSectorCode: {JobSectorCode}",
                        provider.Id,
                        flatRate,
                        inquiry.JobSectorCode);

                    fundingResponseDto = ProvidersCalc.DashboardProviderSelectionForFunding(inquiry, provider, simahClient, fundingResponseDto, dakhleResult, flatRate);
                    if (fundingResponseDto == null)
                    {
                        Log.Error("DashboardProviderSelectionForFunding returned null - ProviderId: {ProviderId}, ProviderKey: {ProviderKey}, FlatRate: {FlatRate}",
                            provider.Id,
                            provider.Key,
                            flatRate);
                        
                        output.referenceId = referenceId;
                        output.statusCode = StatusCodeEnum.Failure;
                        return output;
                    }

                    Log.Information("Dashboard calculation completed - ProviderId: {ProviderId}, AmountFinancing: {AmountFinancing}, MonthlyPayment: {MonthlyPayment}",
                        provider.Id,
                        fundingResponseDto.AmountFinancing,
                        fundingResponseDto.MonthlyPayment);

                    output = PrepareOutput4DashboardProvider(inquiry, provider, referenceId, fundingResponseDto);

                    Log.Information("Dashboard output prepared - ProviderId: {ProviderId}, OutputStatusCode: {StatusCode}, OutputAmountFinancing: {AmountFinancing}, OutputProviderId: {OutputProviderId}",
                        provider.Id,
                        output.statusCode,
                        output.amountFinancing,
                        output.providerId);
                }
              
                await SaveFundingResponse(inquiry, provider, fundingRequest, referenceId, fundingResponseDto, Constants.ProductTypeId, token);
                var updatedRow = await _unitOfWork.FundingResponse.UpdateFundingResponsePaymentStatus(referenceId, _globalInfo.UserId, false, token);
                //FillAttachmentfromfinanceprovider(result, fundingResponse, token);
                //FillAttachmentToUploadByClient(result, fundingResponse);

                return output;
            }
			catch (Exception ex)
			{
				Log.Error(ex, "GetQuotation failed for provider {ProviderId}", provider.Id);
				return new GetAllFinalFundingOutputDto
				{
					statusCode = StatusCodeEnum.Failure
				};
			}
			finally
            {
                _dbLock.Release();
            }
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
                ProductType = 34 // PLN - Personal Finance
            };
            var SimahNewEntity = await _simahService.GetClientSimahReport(simahinput, token);
            if (SimahNewEntity != null && SimahNewEntity.Result != null)
            {
                SimahReport = SimahNewEntity.Result;
                user.SimahReportId = (int)SimahNewEntity.Result.Id;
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

        private async Task SaveFundingResponse(
            InquiryRequest inquiry, 
            Provider provider, 
            FundingRequest fundingRequest, 
            string referenceId, 
            FundingResponseDto result, 
            int productTypeId,
            CancellationToken token)
        {
            var fundingResponse = Mapper.MapperObject.Mapper.Map<FundingResponse>(result);
            fundingResponse.ReferenceId = referenceId;
            fundingResponse.ProviderId = provider.Id;
            fundingResponse.ProviderName = provider.Key;
            fundingResponse.FundingRequestId = fundingRequest.Id;
            fundingResponse.ExternalId = fundingRequest.ExternalId;
            fundingRequest.CreateUser = _globalInfo.UserId;
            fundingRequest.CreateUserName = _globalInfo.UserName;
            fundingRequest.CreateDate = DateTime.Now;

            //Remove after integrate with banks
            fundingResponse.AmountFinancing = inquiry.LoanAmount;
            fundingResponse.TotalAmountFinancing = fundingResponse.AmountFinancing + fundingResponse.AdminFees +
                                                   fundingResponse.ProfitRate;


            fundingResponse.Attachmentfromfinanceprovider = new List<FundingResponseAttachment>();
            fundingResponse.ProductTypeId = productTypeId;
            fundingResponse.QuotationNo = result.QuotationNo;

            fundingResponse.IsInititalFunding = false;
            await _unitOfWork.FundingResponse.AddAsync(fundingResponse, token);
            await _unitOfWork.CompleteAsync(token);
        }

        private async Task<BaseOutput<DakhleeClient>> GetDakhleeData(InquiryRequest inquiry, SimahClient simahClient, CancellationToken token)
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

        private static GetAllFinalFundingOutputDto PrepareOutput4IntegrationProvider(Provider provider, string referenceId, FundingResponseDto result)
        {
            GetAllFinalFundingOutputDto output = Mapper.MapperObject.Mapper.Map<GetAllFinalFundingOutputDto>(result);
            output.referenceId = referenceId;
            output.key = provider.Key;

            output.provider = Mapper.MapperObject.Mapper.Map<GetProviderListOutputSmallDto>(provider);
            output.providerId = provider.Id;
            output.isInitialOffer = false;
            output.statusCode = StatusCodeEnum.Success;

            return output;
        }

        private GetAllFinalFundingOutputDto PrepareOutput4DashboardProvider(InquiryRequest inquiry, Provider provider, string referenceId,
            FundingResponseDto result)
        {
            GetAllFinalFundingOutputDto output = Mapper.MapperObject.Mapper.Map<GetAllFinalFundingOutputDto>(result);
            output.referenceId = referenceId; //for testing only 
            output.amountFinancing = result.AmountFinancing;
            output.maxLimitOfFinancing = result.MaxLimitOfFinancing;
            output.monthlyPayment = result.MonthlyPayment;
            output.flatRate = result.FlatRate;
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

        private void FillAttachmentToUploadByClient(FundingResponseDto result, FundingResponse fundingResponse)
        {
            if (fundingResponse?.AttachmentToUploadByClient?.Count > 0)
            {
                fundingResponse.AttachmentToUploadByClient = new List<RequestedProviderAttachment>();
                foreach (var item in result.AttachmentToUploadByClient)
                {
                    var attach = RequestedProviderAttachment.Create(Convert.ToInt32(fundingResponse.ProviderId), item.AttachmentCode.Value, _globalInfo.UserId,
                        item.AttachmentNameAr, item.AttachmentNameEn, fundingResponse?.ExternalId, fundingResponse?.ReferenceId);

                    fundingResponse.AttachmentToUploadByClient.Add(attach);
                }
            }
        }

        private void FillAttachmentfromfinanceprovider(FundingResponseDto result, FundingResponse fundingResponse, CancellationToken token)
        {
            if (result?.Attachmentfromfinanceprovider != null)
            {
                foreach (var item in result?.Attachmentfromfinanceprovider)
                {
                    var attach = new FundingResponseAttachment
                    {
                        AttachmentCode = item.AttachmentCode,
                        CreateUser = _globalInfo.UserId,
                        CreateDate = DateTime.Now,
                        AttachmentType = FromAttachmentTypeEnum.FromProvider
                    };
                    attach.AttachmentName = UploadfundingResponseFile(item, token);
                    if (string.IsNullOrEmpty(attach.AttachmentName))
                    {
                        throw new AppException(ExceptionEnum.FailedToSavefundingResponse);
                    }
                    fundingResponse.Attachmentfromfinanceprovider.Add(attach);
                }
            }
        }

        private string UploadfundingResponseFile(AttachmentDto item, CancellationToken token)
        {
            if (item.AttachmentFile == null && item.AttachmentFileName != null)
            {
                using (var webClient = new WebClient())
                {
                    item.AttachmentFile = webClient.DownloadData(item.AttachmentFileName);
                }
            }
            if (item.AttachmentFile == null)
                return null;

            var attachName = _mediator.Send(new UploadFileByteCommand(item.AttachmentFile, item.AttachmentNameEn), token).Result;
            return attachName;
        }

        private async Task<FundingRequest> SaveFundingRequestEntity(GetFundingInputDto input, InquiryRequest inquiry, int productTypeId, long simahClientId, long dakhleeId, CancellationToken token)
        {
            var fundingRequest = await _unitOfWork.FundingRequest.GetFirstOrDefault(input.ExternalId, input.ClientId, productTypeId, token);
            if (fundingRequest == null)
            {
                fundingRequest = Mapper.MapperObject.Mapper.Map<FundingRequest>(input);
                fundingRequest.SetPersonalLoanData(productTypeId, inquiry.Id, _globalInfo.UserId, _globalInfo.UserName, false);
                fundingRequest.SimahClientId = simahClientId;
                fundingRequest.DakhleeId = dakhleeId;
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

        private async Task<FundingRequestDto> GenerateFundingRequestDto(User user, InquiryRequest inquiry, BaseOutput<DakhleeClient> dakhleeoutput, string referenceId, Provider provider, CancellationToken token)
        {
            FundingRequestDto requestModel = Mapper.MapperObject.Mapper.Map<FundingRequestDto>(inquiry);
            requestModel.ReferenceId = referenceId;
            requestModel.ClientSalary = new ClientSalary();
            DakhleeClient dakhleeEntity = dakhleeoutput.Result;
            user.DakhleeClientId = (int)dakhleeEntity.Id;
            await _unitOfWork.CompleteAsync(token);

            Mapper.MapperObject.Mapper.Map(dakhleeEntity, requestModel.ClientSalary, typeof(DakhleeClient), typeof(ClientSalary));

            //var requiredToUploadAttachments = await _unitOfWork.RequestedProviderAttachment.GetAllRequestedFiles((int)provider.Id, inquiry.ExternalId, token);
            //if (requiredToUploadAttachments?.Count > 0)
            //{
            //    requestModel.AttachmentToUploadByClient = new List<AttachmentDto>();

            //    requiredToUploadAttachments.ForEach(item =>
            //    {
            //        requestModel.AttachmentToUploadByClient.Add(new AttachmentDto()
            //        {
            //            AttachmentCode = item.AttachmentCode.GetHashCode(),
            //            AttachmentFile =   _mediator.Send(new GetFileQuery(item.ActualPath),token).Result,
            //            AttachmentNameEn = item.ActualFileName
            //        });

            //    });
            //}
            return requestModel;
        }
    }
}
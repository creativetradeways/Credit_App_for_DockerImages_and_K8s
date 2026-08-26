using CREDIT.AutoLeasing.Application.Services.FileServic.Commands.GetFile;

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
using CREDIT.AutoLeasing.Application.Services.UseCases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Core.Entities.CREDIT.Vehicle;
using CREDIT.Integration.Core.Dto.Integeration.Dakhlee.Input;
using System.IO;
using CREDIT.Core;
using System.Net.Http;
using CREDIT.Infrastructure.File.UploadFileByte;
using CREDIT.Application.Calculators.CreditAssessment.Queries.CheckFinalUserElegibilityForProvider;
using CREDIT.Integration.Core.Dto.Integeration.Dakhlee;
using CREDIT.Application.Calculators.AbdullaCalculator.Offer;
using CREDIT.Application.Calculators.AbdullaCalculator;
using CREDIT.Application.Calculators.SahlCalculator;
using CREDIT.Integration.Core.Dto.Integeration.Simah.OutPut;
using System.Globalization;
using CREDIT.Application.Calculators;
using CREDIT.Integration.Application.Services.Interfaces;
using CREDIT.Application.DTO.Dto.CreditAssessment.Output;
using CREDIT.Application.DTO.Dto.Inquiry.Output;
using CREDIT.Application.DTO.Dto.Funding.Input;
using CREDIT.Application.DTO.Dto.Funding.Output;

namespace CREDIT.AutoLeasing.Application.Services.Funding.Commands.GetFunding
{
    public class GetFundingCommandHandler : IRequestHandler<GetFundingCommand, GetFundingOutputDto>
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

        public GetFundingCommandHandler(
            IUnitOfWork unitOfWork,
            IYakeenService yakeenService,
            IFundingProviderFactory fundingProviderFactory,
            IUtilities utilities,
            GlobalInfo globalInfo,
            IDakhleeService dakhleeService, 
            ISimahService simahService,
            AppSettingsConfiguration settings, 
           IMediator mediator
            )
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
        }
        public async Task<GetFundingOutputDto> Handle(GetFundingCommand request, CancellationToken token)
        {
            var output = new GetFundingOutputDto();
            User user = await _unitOfWork.User.GetFirstOrDefault(request.input.ClientId, token);
            if (user is null)
                throw new AppException(ExceptionEnum.UserNotFound);

            InquiryRequest inquiry = await _unitOfWork.InquiryRequest.GetFirstOrDefault(request.input.ExternalId, request.input.ClientId, Constants.ProductTypeId, token);
            if (inquiry == null)
                throw new AppException(ExceptionEnum.InquiryNotFound);

            var provider = await _unitOfWork.Provider.GetById(request.input.ProviderId, token);
            if (provider == null)
                throw new AppException(ExceptionEnum.ProviderNotFound);

            string referenceId = _utilities.GetNewReferenceId();
            VehicleDetail CarDetails = null;
            if (request.input.SelectedVehicleId.HasValue)//todo:// SelectedVehicleId is null            
                CarDetails = await _unitOfWork.VehicleDetail.GetVehicleDetailByRequestId(request.input.SelectedVehicleId.Value, token);            

            FundingRequestDto requestModel = FillFundingRequestModel(inquiry, CarDetails, referenceId, token);

            SimahClient simahClient = await GetSimahDetails(user, inquiry, token);
            BaseOutput<DakhleeClient> dakhleeClient = await GetDakhleeClientDetails(user, inquiry, requestModel, simahClient, token);

            FundingRequest fundingRequest = await SaveFundingRequestEntity(request.input, inquiry, Constants.ProductTypeId, simahClient.Id, dakhleeClient.Result.Id, token);

            await FillRequestAttachment(inquiry, provider, requestModel, token);

            FundingResponseDto result = null;
            if (provider.ProviderTypeId == (int)ProviderTypeEnum.Integration)
            {
                var fundingProvider = _fundingProviderFactory.Create(provider);
                if (fundingProvider == null)
                {
                    output.StatusCode = StatusCodeEnum.Failure;
                    return output;
                    //throw new AppException(ExceptionEnum.ProviderNotFound);
                }

                result = fundingProvider.GetFunding(requestModel, user?.Id, GlobalInfo.Channel, request.input.ExternalId, ProductTypeEnum.AutoLeasing, token).Result;
                if (result == null || result.StatusCode != StatusCodeEnum.Success)
                {
                    output.StatusCode = StatusCodeEnum.Failure;
                    return output;
                }

                output = PrepareOutput(request.input, inquiry, provider, CarDetails, referenceId, result, fundingRequest);

            }
            else if (provider.ProviderTypeId == (int)ProviderTypeEnum.Dashboard)
            {
                List<CreditAssessmentProvidersOutputDto> lst_matchedCreditAssessments =
                    await _mediator.Send(new CheckFinalUserElegibilityForProviderQuery(
                        provider.Id, user.Id, inquiry.ProductTypeId, inquiry.ExternalId, fundingRequest.Id), token);

                if (lst_matchedCreditAssessments == null || lst_matchedCreditAssessments.Count < 1)
                {
                    output.ReferenceId = referenceId;
                    output.StatusCode = StatusCodeEnum.Failure;
                    //throw new AppException(ExceptionEnum.CreditAssessmentFailed);
                    return output;
                }

                DakhleeResponseModel dakhleResult = Mapper.MapperObject.Mapper.Map<DakhleeResponseModel>(dakhleeClient.Result);

                //var calculatorSettings = await _unitOfWork.CalculatorSettings.GetByProviderIdByJobSectorId(provider.Id, (long)(inquiry.JobSectorCode ?? 0), token);
                var calculatorSettings = await _unitOfWork.CalculatorSettings.GetCalculatorSettingsRecordByAllFactors(provider.Id, (long)(inquiry.JobSectorCode ?? 0), inquiry.BasicMonthlySalary + inquiry.HousingAllowance + inquiry.TransportationAllowance + inquiry.OtherAllowance, inquiry.ClientIdType.Id, (long?)inquiry.MilitaryRankCode, token);
                decimal flatRate = calculatorSettings?.Pl_FlatRate ?? 0;

                result = ProvidersCalc.DashboardProviderSelectionForFunding(inquiry, provider, simahClient, result, dakhleResult, flatRate);
                output = PrepareOutput4DashboardProvider(inquiry, provider, referenceId, result);

            }

            FundingResponse fundingResponse = await SaveFundingResponse(provider, fundingRequest, referenceId, result, Constants.ProductTypeId, token);
            if (fundingResponse.Id < 1)
                throw new AppException(ExceptionEnum.FailedToSavefundingResponse);

            return output;
        }

        private GetFundingOutputDto PrepareOutput4DashboardProvider(InquiryRequest inquiry, Provider provider, string referenceId,
                FundingResponseDto result)
        {
            GetFundingOutputDto output = Mapper.MapperObject.Mapper.Map<GetFundingOutputDto>(result);
            output.ReferenceId = referenceId; //for testing only 
            output.AmountFinancing = result.AmountFinancing;
            output.MaxLimitOfFinancing = result.MaxLimitOfFinancing;
            output.MonthlyPayment = result.MonthlyPayment;
            output.LoanStartDate = result.LoanStartDate;
            output.LoanEndDate = result.LoanEndDate;
            output.AnnualInterest = result.AnnualInterest;
            output.QuotationNo = result.QuotationNo;
            output.Key = provider.Key;
            output.StatusCode = StatusCodeEnum.Success;
            return output;
        }

        private async Task<FundingRequest> SaveFundingRequestEntity(GetFundingInputDto input, InquiryRequest inquiry, int ProductTypeId, long simahClientId, long dakhleeId, CancellationToken token)
        {
            var fundingRequest = await _unitOfWork.FundingRequest.GetFirstOrDefault(input.ExternalId, input.ClientId, ProductTypeId, token);
            if (fundingRequest == null)
            {
                fundingRequest = Mapper.MapperObject.Mapper.Map<FundingRequest>(input);
                fundingRequest.SetVehicleData(ProductTypeId, inquiry.Id, input.SelectedVehicleId, _globalInfo.UserId, _globalInfo.UserName, false);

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

        private async Task<BaseOutput<DakhleeClient>> GetDakhleeClientDetails(User user, InquiryRequest inquiry, FundingRequestDto requestModel, SimahClient simahClient, CancellationToken token)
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

            DakhleeClient dakhleeEntity = dakhleeoutput?.Result;
            user.DakhleeClientId = (int)dakhleeEntity.Id;
            await _unitOfWork.CompleteAsync(token);

            Mapper.MapperObject.Mapper.Map(dakhleeEntity, requestModel.ClientSalary, typeof(DakhleeClient), typeof(ClientSalary));           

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

        private static GetFundingOutputDto PrepareOutput(GetFundingInputDto input, InquiryRequest inquiry, Provider provider, 
            VehicleDetail CarDetails, string referenceId, FundingResponseDto fundingResponse, FundingRequest fundingRequest)
        {
            GetFundingOutputDto output = Mapper.MapperObject.Mapper.Map<GetFundingOutputDto>(fundingResponse);
            if (fundingRequest.SelectedVehicleId > 0)
            {
                output.VehicleDetail = Mapper.MapperObject.Mapper.Map<VehicleDetailOutputDto>(CarDetails);
            }
            else
            {
                output.VehicleDetail = new VehicleDetailOutputDto
                {
                    VehicleModelCode = inquiry.VehicleModelId.Value,
                    VehicleMakerCode = inquiry.VehicleMakerId.Value,
                    VehicleModelYear = inquiry.VehicleModelYear.Value,
                    VehicleValue = inquiry.VehicleValue,
                    StructureNo = inquiry.StructureNo,
                    QuotationPdf = inquiry.QuotationPdf
                };
            }
            output.VehicleDetail = Mapper.MapperObject.Mapper.Map<VehicleDetailOutputDto>(CarDetails);
            output.ReferenceId = referenceId;
            output.Key = provider.Key;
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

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
using System.IO;
using CREDIT.Core;
using System.Net.Http;
using CREDIT.AutoLeasing.Application.Services.FileServic.Commands.GetFile;
using CREDIT.Infrastructure.File.UploadFileByte;
using CREDIT.Application.Calculators.CreditAssessment.Queries.CheckInitialUserElegibilityForProvider;
using CREDIT.Application.Calculators.SahlCalculator;
using YamlDotNet.Core.Tokens;
using CREDIT.Application.Calculators.AbdullaCalculator;
using CREDIT.Application.Calculators.AbdullaCalculator.Offer;
using System.Globalization;
using CREDIT.Application.Calculators;
using CREDIT.Integration.Application.Services.Interfaces;
using CREDIT.Application.DTO.Dto.CreditAssessment.Output;
using CREDIT.Application.DTO.Dto.Inquiry.Output;
using CREDIT.Application.DTO.Dto.Funding.Input;
using CREDIT.Application.DTO.Dto.Funding.Output;

namespace CREDIT.AutoLeasing.Application.Services.Funding.Commands.GetFunding
{
    public class GetInitialFundingCommandHandler : IRequestHandler<GetInitialFundingCommand, GetInitialFundingOutputDto>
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

        public GetInitialFundingCommandHandler(
            IUnitOfWork unitOfWork,
            IYakeenService yakeenService,
            IFundingProviderFactory fundingProviderFactory,
            IUtilities utilities,
            GlobalInfo globalInfo,
            IDakhleeService dakhleeService, 
            ISimahService simahService,
            AppSettingsConfiguration settings ,
            IMediator mediator)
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
        public async Task<GetInitialFundingOutputDto> Handle(GetInitialFundingCommand request, CancellationToken token)
        {
            var output = new GetInitialFundingOutputDto();
            User user = await _unitOfWork.User.GetFirstOrDefault(request.input.ClientId, token);
            if (user is null)
                throw new AppException(ExceptionEnum.UserNotFound);

            var inquiry = await _unitOfWork.InquiryRequest.GetFirstOrDefault(request.input.ExternalId, request.input.ClientId, Constants.ProductTypeId, token);
            if (inquiry == null)
                throw new AppException(ExceptionEnum.InquiryNotFound);

            var provider = await _unitOfWork.Provider.GetById(request.input.ProviderId.Value, token);
            if (provider == null)
                throw new AppException(ExceptionEnum.ProviderNotFound);

            VehicleDetail CarDetails = null;
            if (request.input.SelectedVehicleId.HasValue)
                CarDetails = await _unitOfWork.VehicleDetail.GetVehicleDetailByRequestId(request.input.SelectedVehicleId.Value, token);

            //_unitOfWork.BeginTran();
            FundingRequest fundingRequest = await SaveFundingRequestEntity(request.input, inquiry, Constants.ProductTypeId, token);

            string referenceId = _utilities.GetNewReferenceId();
            InitialFundingRequestDto requestModel = FillInitialFundingRequest(inquiry, CarDetails, referenceId);
            requestModel.ReferenceId = referenceId;

            await SaveInitialFundingRequest(request.input, inquiry, referenceId, token);

            InitialFundingResponseDto result = null;
            if (provider.ProviderTypeId == (int)ProviderTypeEnum.Integration)
            {
                var fundingProvider = _fundingProviderFactory.Create(provider);
                if (fundingProvider == null)
                {
                    output.Key = provider.Key;
                    output.StatusCode = StatusCodeEnum.Failure;
                    return output;
                    //throw new AppException(ExceptionEnum.ProviderNotFound);
                }

                result = fundingProvider.GetInitialFunding(requestModel, user?.Id, GlobalInfo.Channel, request.input.ExternalId, ProductTypeEnum.AutoLeasing, token);
                if (result == null || result.StatusCode != StatusCodeEnum.Success)
                {
                    output.Key = provider.Key;
                    output.ReferenceId = referenceId;
                    output.StatusCode = StatusCodeEnum.Failure;
                    return output;
                }

                output = PrepareOutput(request.input, inquiry, provider, CarDetails, referenceId, result);
            }
            else if (provider.ProviderTypeId == (int)ProviderTypeEnum.Dashboard)
            {
                List<CreditAssessmentProvidersOutputDto> lst_matchedCreditAssessments =
                    await _mediator.Send(new CheckInitialUserElegibilityForProviderQuery(
                        provider.Id, user.Id, inquiry.ProductTypeId, inquiry.ExternalId, fundingRequest.Id), token);

                if (lst_matchedCreditAssessments == null || lst_matchedCreditAssessments.Count < 1)
                {
                    output.ReferenceId = referenceId;
                    output.StatusCode = StatusCodeEnum.Failure;
                    //throw new AppException(ExceptionEnum.CreditAssessmentFailed);
                    return output;
                }

               // var calculatorSettings = await _unitOfWork.CalculatorSettings.GetByProviderIdByJobSectorId(provider.Id, (long)(inquiry.JobSectorCode ?? 0), token);
                var calculatorSettings = await _unitOfWork.CalculatorSettings.GetCalculatorSettingsRecordByAllFactors(provider.Id, (long)(inquiry.JobSectorCode ?? 0), inquiry.BasicMonthlySalary + inquiry.HousingAllowance + inquiry.TransportationAllowance + inquiry.OtherAllowance, user.ClientTypeId, (long?)inquiry.MilitaryRankCode, token);
               
                decimal flatRate = calculatorSettings?.Pl_FlatRate ?? 0;

                result = ProvidersCalc.DashboardProviderSelectionForInitialFunding(inquiry, provider, result, flatRate);
                output = PrepareOutput4DashboardProvider(inquiry, provider, referenceId, result);
            }

            SaveInitialFundingResponse(request.input, provider, fundingRequest, referenceId, result, Constants.ProductTypeId, token);

            //_unitOfWork.CommitTran();
            return output;
        }

        private GetInitialFundingOutputDto PrepareOutput4DashboardProvider(InquiryRequest inquiry, Provider provider, string referenceId,
            InitialFundingResponseDto result)
        {
            GetInitialFundingOutputDto output = Mapper.MapperObject.Mapper.Map<GetInitialFundingOutputDto>(result);
            output.ReferenceId = referenceId; //for testing only 
            output.AmountFinancing = result.AmountFinancing;
            output.MaxLimitOfFinancing = result.MaxLimitOfFinancing;
            output.MonthlyPayment = result.MonthlyPayment;
            output.LoanStartDate = result.LoanStartDate;
            output.LoanEndDate = result.LoanEndDate;
            output.Key = provider.Key;
            output.QuotationNo = result.QuotationNo;
            output.StatusCode = StatusCodeEnum.Success;
            return output;
        }

        private async Task<FundingRequest> SaveFundingRequestEntity(GetInitialFundingInputDto input, InquiryRequest inquiry, int ProductTypeId, CancellationToken token)
        {
            var fundingRequest = await _unitOfWork.FundingRequest.GetFirstOrDefault(input.ExternalId, input.ClientId, ProductTypeId,token);
            if (fundingRequest == null)
            {
                fundingRequest = Mapper.MapperObject.Mapper.Map<FundingRequest>(input);
                fundingRequest.SetVehicleData(ProductTypeId, inquiry.Id, input.SelectedVehicleId, _globalInfo.UserId, _globalInfo.UserName, true);

                await _unitOfWork.FundingRequest.AddAsync(fundingRequest,token);
                await _unitOfWork.CompleteAsync(token);
                if (fundingRequest.Id < 1)
                {
                    throw new AppException(ExceptionEnum.RecordUpdateFailed);
                }
            }

            return fundingRequest;
        }

        private InitialFundingRequestDto FillInitialFundingRequest(InquiryRequest inquiry, VehicleDetail CarDetails, string referenceId)
        {
            InitialFundingRequestDto requestModel = new InitialFundingRequestDto();

            requestModel.VehicleInformation = new VehicleInformationDTO();
            var quotationfile = inquiry.QuotationPdf;
            inquiry.QuotationPdf = null;
            Mapper.MapperObject.Mapper.Map(inquiry, requestModel, typeof(InquiryRequest), typeof(InitialFundingRequestDto));
            inquiry.QuotationPdf = quotationfile;
            if (!string.IsNullOrEmpty(quotationfile))
            {
                requestModel.QuotationPDF = _mediator.Send(new GetFileQuery(_settings.AttachmentSettings.TempAttachment + "/" + quotationfile)).Result;
            }
            if (!(CarDetails is null))
            {
                Mapper.MapperObject.Mapper.Map(CarDetails, requestModel.VehicleInformation, typeof(VehicleDetail), typeof(VehicleInformationDTO));
                requestModel.QuotationNo = CarDetails.SayarahResponse.QuotationNo;

            }
            requestModel.ReferenceId = referenceId;
            requestModel.InsurranceDetails = new List<InsurranceDetailDto> { new InsurranceDetailDto{
                InsurenecCompanyCode = 1,
                InsurenecCompanyName = "alrajhi",
                PriceDetails = new List<PriceDetailDto>{ new PriceDetailDto
                {
                    Deductible=100,
                    PercentageValue=10,
                    PriceTypeCode = 1,
                    PriceValue = 100
                } }
                }
            };
            return requestModel;
        }

        private async Task SaveInitialFundingRequest(GetInitialFundingInputDto input, InquiryRequest inquiry, string referenceId, CancellationToken token)
        {
            InitialFundingRequest initialRequest = Mapper.MapperObject.Mapper.Map<InitialFundingRequest>(inquiry);
            initialRequest.ExternalId = input.ExternalId;
            initialRequest.InquiryRequestId = inquiry.Id;
            initialRequest.ProductTypeId = inquiry.ProductTypeId;
            initialRequest.ReferenceId = referenceId;
   
            await _unitOfWork.InitialFundingRequest.AddAsync(initialRequest, token);
            await _unitOfWork.CompleteAsync(token);
        }

        private FundingResponse SaveInitialFundingResponse(GetInitialFundingInputDto input, Provider provider, FundingRequest fundingRequest, string referenceId, InitialFundingResponseDto result, int ProductTypeId, CancellationToken token)
        {
            var fundingResponse = Mapper.MapperObject.Mapper.Map<FundingResponse>(result);
            fundingResponse.ReferenceId = referenceId;
            fundingResponse.ProviderId = provider.Id;
            fundingResponse.ProviderName = provider.Key;
            fundingResponse.FundingRequestId = fundingRequest.Id;
            fundingResponse.ExternalId = input.ExternalId;
            fundingResponse.CreateUserName = _globalInfo.UserName;
            fundingResponse.CreateDate = DateTime.Now;
            fundingResponse.CreateUser = _globalInfo.UserId;
            fundingResponse.ProductTypeId = ProductTypeId;

            //files which provider will give to naqdi
            //if (fundingResponse?.Attachmentfromfinanceprovider?.Count > 0)
            //{
            //    fundingResponse.Attachmentfromfinanceprovider = new List<FundingResponseAttachment>();
            //    foreach (var item in result.Attachmentfromfinanceprovider)
            //    {
            //        var attach = new FundingResponseAttachment
            //        {
            //            AttachmentName = item.AttachmentNameEn,
            //            AttachmentCode = item.AttachmentCode,
            //            CreateUser = _globalInfo.UserId,
            //            CreateDate = DateTime.Now,
            //            AttachmentType = FromAttachmentTypeEnum.FromClient
            //        };
            //        //attach.AttachmentName = UploadfundingResponseFile(item);
            //        //todo: commented till we run the staging
            //        if (string.IsNullOrEmpty(attach.AttachmentName))
            //            throw new AppException(ExceptionEnum.FailedToSavefundingResponse);
            //        fundingResponse.Attachmentfromfinanceprovider.Add(attach);
            //    }
            //}
            //requested files to upload from client, but provider will send to naqdi files codes which provider needs.
            //if (result?.AttachmentToUploadByClient?.Count > 0)
            //{
            //    fundingResponse.AttachmentToUploadByClient = new List<RequestedProviderAttachment>();
            //    foreach (var item in result.AttachmentToUploadByClient)
            //    {
            //        var attach = RequestedProviderAttachment.Create((int)provider.Id, item.AttachmentCode.Value, _globalInfo.UserId,
            //            item.AttachmentNameAr, item.AttachmentNameEn, fundingResponse?.ExternalId, fundingResponse?.ReferenceId);

            //        fundingResponse.AttachmentToUploadByClient.Add(attach);
            //    }
            //}
                _unitOfWork.FundingResponse.AddAsync(fundingResponse, token);
            _unitOfWork.CompleteAsync(token);

            return fundingResponse;
        }

        private GetInitialFundingOutputDto PrepareOutput(GetInitialFundingInputDto input, InquiryRequest inquiry, Provider provider, 
            VehicleDetail CarDetails, string referenceId, InitialFundingResponseDto fundingResponse)
        {
            GetInitialFundingOutputDto output = Mapper.MapperObject.Mapper.Map<GetInitialFundingOutputDto>(fundingResponse);
            if (input.SelectedVehicleId > 0)
            {
                output.VehicleDetail = Mapper.MapperObject.Mapper.Map<VehicleDetailOutputDto>(CarDetails);

            }
            else
            {
                output.VehicleDetail = new VehicleDetailOutputDto
                {
                    VehicleModelCode = inquiry.VehicleModelId.Value,
                    VehicleModel = GlobalInfo.Lang == "ar" ? inquiry.VehicleModel.NameAr : inquiry.VehicleModel.NameEn,
                    VehicleMaker = GlobalInfo.Lang == "ar" ? inquiry.VehicleMaker.NameAr : inquiry.VehicleMaker.NameEn,

                    VehicleMakerCode = inquiry.VehicleMakerId.Value,
                    VehicleModelYear = inquiry.VehicleModelYear.Value,
                    VehicleValue = inquiry.VehicleValue,
                    StructureNo = inquiry.StructureNo,
                    QuotationPdf = inquiry.QuotationPdf,


                };
            }
            output.ReferenceId = referenceId; //for testing only 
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

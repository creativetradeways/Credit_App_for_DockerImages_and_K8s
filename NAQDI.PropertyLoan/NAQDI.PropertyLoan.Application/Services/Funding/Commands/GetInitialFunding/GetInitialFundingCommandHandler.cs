using MediatR;
using Microsoft.EntityFrameworkCore;
using CREDIT.Core.Dto.Integraion.Akar;
using CREDIT.Core.Dto.Integraion.Funding;
using CREDIT.Core.Dto.Integraion.Wathq;
using CREDIT.Core.Entities.Funding;
using CREDIT.Core.Entities.Inquiry;
using CREDIT.Core.Entities.Lookups;
using CREDIT.Core.Entities.Property;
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
using CREDIT.PropertyLoan.Application.Services.UseCases;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Infrastructure.File.UploadFileByte;
using CREDIT.Application.Calculators.CreditAssessment.Queries.CheckInitialUserElegibilityForProvider;
using CREDIT.Application.Calculators.AbdullaCalculator.Offer;
using CREDIT.Application.Calculators.AbdullaCalculator;
using CREDIT.Application.Calculators.SahlCalculator;
using System.Globalization;
using CREDIT.Application.Calculators;
using CREDIT.Integration.Application.Services.Interfaces;
using CREDIT.Application.DTO.Dto.CreditAssessment.Output;
using CREDIT.Application.DTO.Dto.Funding.Input;
using CREDIT.Application.DTO.Dto.Funding.Output;

namespace CREDIT.PropertyLoan.Application.Services.Funding.Commands.GetFunding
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
        private readonly IMediator _mediator;

        public GetInitialFundingCommandHandler(
            IUnitOfWork unitOfWork,
            IYakeenService yakeenService,
            IFundingProviderFactory fundingProviderFactory,
            IUtilities utilities,
            GlobalInfo globalInfo,
            IDakhleeService dakhleeService, 
            ISimahService simahService, IMediator mediator)
        {
            _unitOfWork = unitOfWork;
            _yakeenService = yakeenService;
            _fundingProviderFactory = fundingProviderFactory;
            _utilities = utilities;
            _globalInfo = globalInfo;
            _dakhleeService = dakhleeService;            
            _simahService = simahService;
            _mediator = mediator;
        }
        public async Task<GetInitialFundingOutputDto> Handle(GetInitialFundingCommand request, CancellationToken token)
        {
            var output = new GetInitialFundingOutputDto();
            User user = await _unitOfWork.User.GetFirstOrDefault(request.input.ClientId, token);

            var inquiry = await _unitOfWork.InquiryRequest.GetFirstOrDefault(request.input.ExternalId, request.input.ClientId, Constants.ProductTypeId, token);
            if (inquiry == null)
                throw new AppException(ExceptionEnum.InquiryNotFound);


            var provider = await _unitOfWork.Provider.GetById(request.input.ProviderId.Value, token);
            if (provider == null)
                throw new AppException(ExceptionEnum.ProviderNotFound);


           // _unitOfWork.BeginTran();
            FundingRequest fundingRequest = await SaveFundingResquestEntity(request.input, inquiry, Constants.ProductTypeId, token);
            string referenceId;
            InitialFundingRequestDto requestModel;
            FillInitialFundingRequestDto(request.input, inquiry, out referenceId, out requestModel, token);

            InitialFundingRequest initialRequest = await SaveInitialFundingRequest(request.input, inquiry, requestModel, token);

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

                result = fundingProvider.GetInitialFunding(requestModel, user?.Id, GlobalInfo.Channel, request.input.ExternalId, ProductTypeEnum.PropertyLoan, token);
                if (result == null || result.StatusCode != StatusCodeEnum.Success)
                {
                    output.Key = provider.Key;
                    output.ReferenceId = referenceId;
                    output.StatusCode = StatusCodeEnum.Failure;
                    return output;
                }

                output = PrepareInitialFundingOutput(provider, referenceId, result);
            }
            else if (provider.ProviderTypeId == (int)ProviderTypeEnum.Dashboard)
            {
                List<CreditAssessmentProvidersOutputDto> lst_matchedCreditAssessments =
                    await _mediator.Send(new CheckInitialUserElegibilityForProviderQuery(provider.Id, user.Id, inquiry.ProductTypeId, inquiry.ExternalId, initialRequest.Id), token);

                if (lst_matchedCreditAssessments == null || lst_matchedCreditAssessments.Count < 1)
                {
                    output.ReferenceId = referenceId;
                    output.StatusCode = StatusCodeEnum.Failure;
                    //throw new AppException(ExceptionEnum.CreditAssessmentFailed);
                    return output;
                }

                //var calculatorSettings = await _unitOfWork.CalculatorSettings.GetByProviderIdByJobSectorId(provider.Id, (long)inquiry.JobSectorCode, token);
                var calculatorSettings = await _unitOfWork.CalculatorSettings.GetCalculatorSettingsRecordByAllFactors(provider.Id, (long)(inquiry.JobSectorCode ?? 0), inquiry.BasicMonthlySalary + inquiry.HousingAllowance + inquiry.TransportationAllowance + inquiry.OtherAllowance, inquiry.ClientIdType.Id, (long?)inquiry.MilitaryRankCode, token);
                decimal flatRate = calculatorSettings?.Ml_FlatRate ?? 0;

                result = ProvidersCalc.DashboardProviderSelectionForInitialFunding(inquiry, provider, result, flatRate);
                output = PrepareOutput4DashboardProvider(inquiry, provider, referenceId, result);
            }

            await SaveInitialFundingResponse(request.input, provider, fundingRequest, referenceId, result, token);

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

        private async Task<FundingRequest> SaveFundingResquestEntity(GetInitialFundingInputDto input, InquiryRequest inquiry, int productTypeId, CancellationToken token)
        {
            var fundingRequest = await _unitOfWork.FundingRequest.GetFirstOrDefault(input.ExternalId, input.ClientId, productTypeId,token);
            if (fundingRequest == null)
            {
                fundingRequest = Mapper.MapperObject.Mapper.Map<FundingRequest>(input);
                fundingRequest.SetPropertyData(productTypeId, inquiry.Id, input.AqarId, _globalInfo.UserId, _globalInfo.UserName, true);
                                
                await _unitOfWork.FundingRequest.AddAsync(fundingRequest,token);
                await _unitOfWork.CompleteAsync(token);
                if (fundingRequest.Id < 1)
                {
                    throw new AppException(ExceptionEnum.RecordUpdateFailed);
                }
            }

            return fundingRequest;
        }

        private void FillInitialFundingRequestDto(GetInitialFundingInputDto input, InquiryRequest inquiry, out string referenceId, out InitialFundingRequestDto requestModel, CancellationToken token)
        {
            referenceId = _utilities.GetNewReferenceId();
            requestModel = Mapper.MapperObject.Mapper.Map<InitialFundingRequestDto>(inquiry);
            requestModel.ReferenceId = referenceId;

            if (input.AqarId.HasValue)
            {
                AqarDetail aqarDetail = _unitOfWork.AqarDetail.Find(x => x.Id == input.AqarId.Value, token)
                    .Include(x => x.ContentsOFProperty)
                    .Include(x => x.AdditionalInformation)
                    .Include(x => x.FeaturesAndAmenities)
                    .Include(x => x.LocationandNearby).FirstOrDefault();

                AqarDetailDto dto = Mapper.MapperObject.Mapper.Map<AqarDetailDto>(aqarDetail);
                requestModel.ContentsOfProperty = dto.ContentsOFProperty;
                requestModel.AdditionalInformation = dto.AdditionalInformation;
                requestModel.FeaturesAndAmenities = dto.FeaturesAndAmenities;
                requestModel.LocationAndNearby = dto.LocationandNearby;
                requestModel.FixturesAndFittings = dto.FixturesandFittings;
                requestModel.PropertyFile = dto.PropertyFile;
                requestModel.PropertyPicture = dto.PropertyPicture;
            }
            else
            {
                var watheqDetails = _unitOfWork.WatheqDetail.Find(x => x.SaqNo == inquiry.SAQNo, token)
                    .Include(x => x.DeedDetails)
                    .Include(x => x.CourtDetails)
                    .Include(x => x.DeedInfo)
                    .Include(x => x.OwnerDetails)
                    .Include(x => x.DeedLimitsDetails)
                    .Include(x => x.RealEstateDetails)
                    .FirstOrDefault();

                WatheqResponseDto dto = Mapper.MapperObject.Mapper.Map<WatheqResponseDto>(watheqDetails);
                requestModel.RealEstateDeedDetials = JsonConvert.SerializeObject(dto);
            }

            requestModel.OwnerMobileNumber = inquiry.OwnerPhoneNo;
        }

        private async Task<InitialFundingRequest> SaveInitialFundingRequest(GetInitialFundingInputDto input, InquiryRequest inquiry, InitialFundingRequestDto requestModel, CancellationToken token)
        {
            InitialFundingRequest initialRequest = Mapper.MapperObject.Mapper.Map<InitialFundingRequest>(requestModel);
            initialRequest.ExternalId = input.ExternalId;
            initialRequest.InquiryRequestId = inquiry.Id;
            initialRequest.ProductTypeId = inquiry.ProductTypeId;


            await _unitOfWork.InitialFundingRequest.AddAsync(initialRequest, token);
            await _unitOfWork.CompleteAsync(token);
            return initialRequest;
        }

        private async Task SaveInitialFundingResponse(GetInitialFundingInputDto input, Provider provider, FundingRequest fundingRequest, string referenceId, InitialFundingResponseDto result, CancellationToken token)
        {
            var fundingResponse = Mapper.MapperObject.Mapper.Map<FundingResponse>(result);
            fundingResponse.ReferenceId = referenceId;
            fundingResponse.ProviderId = provider.Id;
            fundingResponse.ProviderName = provider.Key;
            fundingResponse.FundingRequestId = fundingRequest.Id;
            fundingResponse.ExternalId = input.ExternalId;
            fundingResponse.CreateUserName = _globalInfo.UserName;
            fundingResponse.ProductTypeId = Constants.ProductTypeId;

            //files which provider will give to naqdi
            //if (fundingResponse?.Attachmentfromfinanceprovider?.Count > 0)
            //{
            //    fundingResponse.Attachmentfromfinanceprovider = new List<FundingResponseAttachment>();
            //    foreach (var item in result.Attachmentfromfinanceprovider)
            //    {
            //        var attach = new FundingResponseAttachment
            //        {
            //            AttachmentCode = item.AttachmentCode,
            //            CreateUser = _globalInfo.UserId,
            //            CreateDate = DateTime.Now,
            //            AttachmentType = FromAttachmentTypeEnum.FromClient
            //        };
            //        attach.AttachmentName = UploadfundingResponseFile(item, token);
            //        if (string.IsNullOrEmpty(attach.AttachmentName))
            //        {
            //            throw new AppException(ExceptionEnum.FailedToSavefundingResponse);
            //        }
            //        fundingResponse.Attachmentfromfinanceprovider.Add(attach);
            //    }
            //}
            ////requested files to upload from client, but provider will send to naqdi files codes which provider needs.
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

            await _unitOfWork.FundingResponse.AddAsync(fundingResponse, token);
            await _unitOfWork.CompleteAsync(token);
        }

        private GetInitialFundingOutputDto PrepareInitialFundingOutput(Provider provider, string referenceId, InitialFundingResponseDto result)
        {
            GetInitialFundingOutputDto output = Mapper.MapperObject.Mapper.Map<GetInitialFundingOutputDto>(result);
            output.ReferenceId = referenceId; //for testing only 
            output.Key = provider.Key;
            //_unitOfWork.CommitTran();
            return output;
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

    }
}

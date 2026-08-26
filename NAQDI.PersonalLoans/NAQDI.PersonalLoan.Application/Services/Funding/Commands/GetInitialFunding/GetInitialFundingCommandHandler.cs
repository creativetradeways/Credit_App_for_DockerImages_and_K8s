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
using CREDIT.Application.Calculators.CreditAssessment.Queries.CheckInitialUserElegibilityForProvider;
using YamlDotNet.Core.Tokens;
using CREDIT.Application.Calculators.AbdullaCalculator;
using CREDIT.Application.Calculators.AbdullaCalculator.Offer;
using System.Globalization;
using CREDIT.Application.Calculators;
using CREDIT.Integration.Application.Services.Interfaces;
using CREDIT.Application.DTO.Dto.CreditAssessment.Output;
using CREDIT.Application.DTO.Dto.Funding.Input;
using CREDIT.Application.DTO.Dto.Funding.Output;

namespace CREDIT.PersonalLoan.Application.Services.Funding.Commands.GetFunding
{
    public class GetInitialFundingCommandHandler : IRequestHandler<GetInitialFundingCommand, GetInitialFundingOutputDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IYakeenService _yakeenService;
        private readonly IFundingProviderFactory _fundingProviderFactory;
        private readonly IUtilities _utilities;
        private readonly GlobalInfo _globalInfo;
        private readonly IDakhleeService _dakhleeService;
        private readonly IMediator _mediator;
        private readonly ISimahService _simahService;

        public GetInitialFundingCommandHandler(
            IUnitOfWork unitOfWork,
            IYakeenService yakeenService,
            IFundingProviderFactory fundingProviderFactory,
            IUtilities utilities,
            GlobalInfo globalInfo,
            IDakhleeService dakhleeService,
            IMediator mediator,
            ISimahService simahService)
        {
            _unitOfWork = unitOfWork;
            _yakeenService = yakeenService;
            _fundingProviderFactory = fundingProviderFactory;
            _utilities = utilities;
            _globalInfo = globalInfo;
            _dakhleeService = dakhleeService;
            _mediator = mediator;
            _simahService = simahService;
        }
        public async Task<GetInitialFundingOutputDto> Handle(GetInitialFundingCommand request, CancellationToken token)
        {
            var output = new GetInitialFundingOutputDto();
            User user = await _unitOfWork.User.GetFirstOrDefault(request.input.ClientId, token);
            if (user == null)
                throw new AppException(ExceptionEnum.UserNotFound);

            var inquiry = await _unitOfWork.InquiryRequest.GetFirstOrDefault(request.input.ExternalId, request.input.ClientId, Constants.ProductTypeId, token);
            if (inquiry == null)
                throw new AppException(ExceptionEnum.InquiryNotFound);

            var provider = await _unitOfWork.Provider.GetById(request.input.ProviderId.Value, token);
            if (provider == null)
                throw new AppException(ExceptionEnum.ProviderNotFound);

            if (provider.IsDeleted || provider.IsActive == false)
            {
                output.StatusCode = StatusCodeEnum.Failure;
                return output;
            }

            var yakeenUser = await _yakeenService.SaudiOrNonSaudiByNin(inquiry.ClientId, inquiry.ClientDateOfBirth, token);
            if (yakeenUser.ErrorCode != BaseOutput<YakeenSaudiOrNonSauidiByNinOutPutDTO>.ErrorCodes.Success)
                throw new CREDIT.Auth.Core.Global.AppException(CREDIT.Auth.Core.Enum.AuthExceptionEnum.YakeenClientNotFound);

            //_unitOfWork.BeginTran();
            FundingRequest fundingRequest = await SaveFundingRequestEntity(request.input, inquiry, Constants.ProductTypeId, token);

            string referenceId = _utilities.GetNewReferenceId();
            InitialFundingRequestDto requestModel = Mapper.MapperObject.Mapper.Map<InitialFundingRequestDto>(inquiry);
            requestModel.ReferenceId = referenceId;

            await SaveInitilialFundingRequest(request.input, user, requestModel, inquiry, token);

            InitialFundingResponseDto result = null;
            if (provider.ProviderTypeId == (int)ProviderTypeEnum.Integration)
            {
                var fundingProvider = _fundingProviderFactory.Create(provider);
                if (fundingProvider == null)
                {
                    output.StatusCode = StatusCodeEnum.Failure;
                    return output;
                    //throw new AppException(ExceptionEnum.ProviderNotFound);
                }

                result = fundingProvider.GetInitialFunding(requestModel, user?.Id, GlobalInfo.Channel, request.input.ExternalId, ProductTypeEnum.PersonalLoan, token);
                if (result == null || result.StatusCode != StatusCodeEnum.Success)
                {
                    output.ReferenceId = referenceId;
                    output.StatusCode = StatusCodeEnum.Failure;
                    return output;
                }

                output = PrepareOutput4IntegrationProvider(inquiry, provider, referenceId, result);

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

                //var calculatorSettings = await _unitOfWork.CalculatorSettings.GetByProviderIdByJobSectorId(provider.Id, (long)(inquiry.JobSectorCode ?? 0), token);
                var calculatorSettings = await _unitOfWork.CalculatorSettings.GetCalculatorSettingsRecordByAllFactors(provider.Id, (long)(inquiry.JobSectorCode ?? 0), inquiry.BasicMonthlySalary + inquiry.HousingAllowance + inquiry.TransportationAllowance + inquiry.OtherAllowance, inquiry.ClientIdType.Id, (long?)inquiry.MilitaryRankCode, token);
                decimal flatRate = calculatorSettings?.Pl_FlatRate ?? 0;

                result = ProvidersCalc.DashboardProviderSelectionForInitialFunding(inquiry, provider, result, flatRate);
                output = PrepareOutput4DashboardProvider(inquiry, provider, referenceId, result);
            }

            FundingResponse fundingResponse = InitFundingResponseEntity(request.input, provider, fundingRequest, referenceId, result, Constants.ProductTypeId);

            //FillAttachmentfromfinanceprovider(result, fundingResponse, token);

            //FillAttachmentToUploadByClient(provider, result, fundingResponse);

            await _unitOfWork.FundingResponse.AddAsync(fundingResponse, token);
            await _unitOfWork.CompleteAsync(token);

            //_unitOfWork.CommitTran();
            return output;
        }        

        private async Task<FundingRequest> SaveFundingRequestEntity(GetInitialFundingInputDto input, InquiryRequest inquiry, int ProductTypeId, CancellationToken token)
        {
            var fundingRequest = await _unitOfWork.FundingRequest.GetFirstOrDefault(input.ExternalId, input.ClientId, ProductTypeId, token);
            if (fundingRequest == null)
            {
                fundingRequest = Mapper.MapperObject.Mapper.Map<FundingRequest>(input);
                fundingRequest.SetPersonalLoanData(ProductTypeId, inquiry.Id, _globalInfo.UserId, _globalInfo.UserName, true);

                await _unitOfWork.FundingRequest.AddAsync(fundingRequest, token);
                await _unitOfWork.CompleteAsync(token);
                if (fundingRequest.Id < 1)
                {
                    throw new AppException(ExceptionEnum.RecordUpdateFailed);
                }
            }

            return fundingRequest;
        }

        private async Task SaveInitilialFundingRequest(GetInitialFundingInputDto input, User user, InitialFundingRequestDto requestModel,
            InquiryRequest inquiry, CancellationToken token)
        {
            InitialFundingRequest initialRequest = new InitialFundingRequest();
            initialRequest.ExternalId = input.ExternalId;
            initialRequest.InquiryRequestId = inquiry.Id;
            initialRequest.ProductTypeId = inquiry.ProductTypeId;
            initialRequest.UserId = user.Id;
            
            await _unitOfWork.InitialFundingRequest.AddAsync(initialRequest, token);
            await _unitOfWork.CompleteAsync(token);
        }

        private FundingResponse InitFundingResponseEntity(GetInitialFundingInputDto input, Provider provider, FundingRequest fundingRequest, string referenceId, InitialFundingResponseDto result, int productTypeId)
        {
            var fundingResponse = Mapper.MapperObject.Mapper.Map<FundingResponse>(result);
            fundingResponse.ReferenceId = referenceId;
            fundingResponse.ProviderId = provider.Id;
            fundingResponse.ProviderName = provider.Key;
            fundingResponse.FundingRequestId = fundingRequest.Id;
            fundingResponse.ExternalId = input.ExternalId;
            fundingResponse.CreateUserName = _globalInfo.UserName;
            fundingResponse.ProductTypeId = productTypeId;
            fundingResponse.QuotationNo = result.QuotationNo;
            return fundingResponse;
        }

        private void FillAttachmentfromfinanceprovider(InitialFundingResponseDto result, FundingResponse fundingResponse, CancellationToken token)
        {
            if (fundingResponse?.Attachmentfromfinanceprovider?.Count > 0)
            {
                fundingResponse.Attachmentfromfinanceprovider = new List<FundingResponseAttachment>();
                foreach (var item in result.Attachmentfromfinanceprovider)
                {
                    var attach = new FundingResponseAttachment
                    {
                        AttachmentCode = item.AttachmentCode,
                        CreateUser = _globalInfo.UserId,
                        CreateDate = DateTime.Now,
                        AttachmentType = FromAttachmentTypeEnum.FromClient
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

        private void FillAttachmentToUploadByClient(Provider provider, InitialFundingResponseDto result, FundingResponse fundingResponse)
        {
            if (result?.AttachmentToUploadByClient?.Count > 0)
            {
                fundingResponse.AttachmentToUploadByClient = new List<RequestedProviderAttachment>();
                foreach (var item in result.AttachmentToUploadByClient)
                {
                    var attach = RequestedProviderAttachment.Create((int)provider.Id, item.AttachmentCode.Value, _globalInfo.UserId,
                        item.AttachmentNameAr, item.AttachmentNameEn, fundingResponse?.ExternalId, fundingResponse?.ReferenceId);

                    fundingResponse.AttachmentToUploadByClient.Add(attach);
                }
            }
        }

        private GetInitialFundingOutputDto PrepareOutput4IntegrationProvider(InquiryRequest inquiry, Provider provider, string referenceId, InitialFundingResponseDto result)
        {
            GetInitialFundingOutputDto output = Mapper.MapperObject.Mapper.Map<GetInitialFundingOutputDto>(result);
            output.ReferenceId = referenceId; //for testing only 
            output.AmountFinancing = inquiry.LoanAmount;
            output.MaxLimitOfFinancing = inquiry.BasicMonthlySalary * 17;
            output.MonthlyPayment = Math.Ceiling(inquiry.BasicMonthlySalary / inquiry.FinancePeriod);
            output.Key = provider.Key;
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
            output.FlatRate = result.FlatRate;
            output.LoanStartDate = result.LoanStartDate;
            output.LoanEndDate = result.LoanEndDate;
            output.Key = provider.Key;
            output.QuotationNo = result.QuotationNo;
            output.StatusCode = StatusCodeEnum.Success;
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

            var attachName = _mediator.Send(new UploadFileByteCommand(item.AttachmentFile, item.AttachmentNameEn),token).Result;
            return attachName;
        }

    }
}

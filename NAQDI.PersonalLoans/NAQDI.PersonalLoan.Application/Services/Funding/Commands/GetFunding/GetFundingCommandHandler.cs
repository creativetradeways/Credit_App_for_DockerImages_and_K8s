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

namespace CREDIT.PersonalLoan.Application.Services.Funding.Commands.GetFunding
{
    public class GetFundingCommandHandler : IRequestHandler<GetFundingCommand, GetFundingOutputDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IYakeenService _yakeenService;
        private readonly IFundingProviderFactory _fundingProviderFactory;
        private readonly IUtilities _utilities;
        private readonly GlobalInfo _globalInfo;
        private readonly IDakhleeService _dakhleeService;
        private readonly IMediator _mediator;
        private readonly ISimahService _simahService;

        public GetFundingCommandHandler(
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
        public async Task<GetFundingOutputDto> Handle(GetFundingCommand request, CancellationToken token)
        {
            var output = new GetFundingOutputDto();

            User user = await _unitOfWork.User.GetFirstOrDefault(request.input.ClientId, token);
            if (user == null)
                throw new AppException(ExceptionEnum.UserNotFound);

            var inquiry = await _unitOfWork.InquiryRequest.GetFirstOrDefault(request.input.ExternalId, request.input.ClientId, Constants.ProductTypeId, token);
            if (inquiry == null)
                throw new AppException(ExceptionEnum.InquiryNotFound);

            var provider = await _unitOfWork.Provider.GetById(request.input.ProviderId, token);
            if (provider == null)
                throw new AppException(ExceptionEnum.ProviderNotFound);

            if (provider.IsDeleted || provider.IsActive == false)
            {
                output.StatusCode = StatusCodeEnum.Failure;
                return output;
            }

            var yakeenClientOutput = await _yakeenService.SaudiOrNonSaudiByNin(user.ClientId, inquiry.ClientDateOfBirth, token);
            if (yakeenClientOutput.ErrorCode != BaseOutput<YakeenSaudiOrNonSauidiByNinOutPutDTO>.ErrorCodes.Success)
                throw new CREDIT.Auth.Core.Global.AppException(CREDIT.Auth.Core.Enum.AuthExceptionEnum.YakeenClientNotFound);

            SimahClient simahClient = await GetSimahDetails(user, inquiry, token);
            BaseOutput<DakhleeClient> dakhleeoutput = await GetDakhleeData(inquiry, simahClient, token);
            await SaveDakhleeClientIdOnUser(user, dakhleeoutput, token);

            FundingRequest fundingRequest = await SaveFundingRequestEntity(request.input, inquiry, Constants.ProductTypeId, simahClient.Id, dakhleeoutput.Result.Id, token);
            string referenceId = _utilities.GetNewReferenceId();
            FundingRequestDto requestModel = await GenerateFundingRequestDto(user, inquiry, dakhleeoutput, referenceId, provider, token);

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

                result = fundingProvider.GetFunding(requestModel, user?.Id, GlobalInfo.Channel, request.input.ExternalId, ProductTypeEnum.PersonalLoan, token).Result;
                if (result == null || result.StatusCode != StatusCodeEnum.Success)
                {
                    output.StatusCode = StatusCodeEnum.Failure;
                    return output;
                }

                output = PrepareOutput4IntegrationProvider(provider, referenceId, result);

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

                DakhleeResponseModel dakhleResult = Mapper.MapperObject.Mapper.Map<DakhleeResponseModel>(dakhleeoutput.Result);

                //var calculatorSettings = await _unitOfWork.CalculatorSettings.GetByProviderIdByJobSectorId(provider.Id, (long)(inquiry.JobSectorCode ?? 0), token);
                var calculatorSettings = await _unitOfWork.CalculatorSettings.GetCalculatorSettingsRecordByAllFactors(provider.Id, (long)(inquiry.JobSectorCode ?? 0), inquiry.BasicMonthlySalary + inquiry.HousingAllowance + inquiry.TransportationAllowance + inquiry.OtherAllowance, inquiry.ClientIdType.Id, (long?)inquiry.MilitaryRankCode, token);
                decimal flatRate = calculatorSettings?.Pl_FlatRate ?? 0;

                result = ProvidersCalc.DashboardProviderSelectionForFunding(inquiry, provider, simahClient, result, dakhleResult, flatRate);
                output = PrepareOutput4DashboardProvider(inquiry, provider, referenceId, result);
            }


            FundingResponse fundingResponse = InitFundingResponseEntity(inquiry, provider, fundingRequest, referenceId, result, Constants.ProductTypeId);

            //FillAttachmentfromfinanceprovider(result, fundingResponse, token);

            //FillAttachmentToUploadByClient(result, fundingResponse);

            await SaveFundingResponse(fundingResponse, token);
            if (fundingResponse.Id < 1)
                throw new AppException(ExceptionEnum.FailedToSavefundingResponse);

            return output;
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

        private FundingResponse InitFundingResponseEntity(InquiryRequest inquiry, Provider provider, FundingRequest fundingRequest, string referenceId, FundingResponseDto result, int productTypeId)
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
            return fundingResponse;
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

        private async Task SaveFundingResponse(FundingResponse fundingResponse, CancellationToken token)
        {
            await _unitOfWork.FundingResponse.AddAsync(fundingResponse, token);
            await _unitOfWork.CompleteAsync(token);
        }

        private static GetFundingOutputDto PrepareOutput4IntegrationProvider(Provider provider, string referenceId, FundingResponseDto result)
        {
            GetFundingOutputDto output = Mapper.MapperObject.Mapper.Map<GetFundingOutputDto>(result);
            output.ReferenceId = referenceId;
            output.Key = provider.Key;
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
            output.FlatRate = result.FlatRate;
            output.LoanStartDate = result.LoanStartDate;
            output.LoanEndDate = result.LoanEndDate;
            output.AnnualInterest = result.AnnualInterest;
            output.QuotationNo = result.QuotationNo;
            output.Key = provider.Key;
            output.StatusCode = StatusCodeEnum.Success;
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
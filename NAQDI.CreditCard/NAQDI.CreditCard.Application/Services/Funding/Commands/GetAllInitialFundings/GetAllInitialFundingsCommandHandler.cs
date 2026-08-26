using CREDIT.Application.Calculators;
using CREDIT.Application.Calculators.CreditAssessment.Queries.CheckInitialUserElegibilityForProvider;
using CREDIT.Application.DTO.Dto.CreditAssessment.Output;
using CREDIT.Application.DTO.Dto.Funding.Input;
using CREDIT.Application.DTO.Dto.Funding.Output;
using CREDIT.Application.DTO.Dto.Providers.Output;
using CREDIT.Core.Dto.Integraion.Funding;
using CREDIT.Core.Entities.Funding;
using CREDIT.Core.Entities.Inquiry;
using CREDIT.Core.Entities.Providers;
using CREDIT.Core.Entities.Users;
using CREDIT.Core.Enum;
using CREDIT.Core.Global;
using CREDIT.Core.Helpers;
using CREDIT.Core.Inegration.Funding;
using CREDIT.Core.UnitOfWork;
using CREDIT.Infrastructure.File.UploadFileByte;
using CREDIT.Integration.Application.Services.Interfaces;
using CREDIT.Integration.Core.Dto.IDto;
using CREDIT.Integration.Core.Dto.Integeration.Yakeen.OutPut;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.CreditCard.Application.Services.Funding.Commands.GetAllInitialFundings
{
	public class GetAllInitialFundingsCommandHandler : IRequestHandler<GetAllInitialFundingsCommand, List<GetAllInitialFundingOutputDto>>
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly IYakeenService _yakeenService;
		private readonly IFundingProviderFactory _fundingProviderFactory;
		private readonly IUtilities _utilities;
		private readonly GlobalInfo _globalInfo;
		private readonly IDakhleeService _dakhleeService;
		private readonly IMediator _mediator;
		private readonly ISimahService _simahService;

		public GetAllInitialFundingsCommandHandler(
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
		public async Task<List<GetAllInitialFundingOutputDto>> Handle(GetAllInitialFundingsCommand request, CancellationToken token)
		{
			var output = new List<GetAllInitialFundingOutputDto>();
			User user = await _unitOfWork.User.GetFirstOrDefault(request.input.ClientId, token);
			if (user == null)
				throw new AppException(ExceptionEnum.UserNotFound);

			var inquiry = await _unitOfWork.InquiryRequest.GetFirstOrDefault(request.input.ExternalId, request.input.ClientId, Constants.ProductTypeId, token);
			if (inquiry == null)
				throw new AppException(ExceptionEnum.InquiryNotFound);

			var yakeenUser = await _yakeenService.SaudiOrNonSaudiByNin(inquiry.ClientId, inquiry.ClientDateOfBirth, token);
			if (yakeenUser.ErrorCode != BaseOutput<YakeenSaudiOrNonSauidiByNinOutPutDTO>.ErrorCodes.Success)
				throw new CREDIT.Auth.Core.Global.AppException(CREDIT.Auth.Core.Enum.AuthExceptionEnum.YakeenClientNotFound);

			List<Provider> providers = await _unitOfWork.Provider.GetAllAsync(token);
			providers = providers.Where(x => x.IsDeleted == false && x.IsActive).ToList();

			foreach (var provider in providers)
			{
				output.Add(new GetAllInitialFundingOutputDto());

				FundingRequest fundingRequest = await SaveFundingRequestEntity(request.input, inquiry, Constants.ProductTypeId, token);

				string referenceId = _utilities.GetNewReferenceId();
				InitialFundingRequestDto requestModel = Mapper.MapperObject.Mapper.Map<InitialFundingRequestDto>(inquiry);
				requestModel.ReferenceId = referenceId;

				await SaveInitilialFundingRequest(request.input, user, requestModel, inquiry, token);

				InitialFundingResponseDto initialFundResponseDto = null;
				if (provider.ProviderTypeId == (int)ProviderTypeEnum.Integration)
				{
					var fundingProvider = _fundingProviderFactory.Create(provider);
					if (fundingProvider == null)
					{
						output.Last().statusCode = StatusCodeEnum.Failure;
						continue;
						//throw new AppException(ExceptionEnum.ProviderNotFound);
					}

					initialFundResponseDto = fundingProvider.GetInitialFunding(requestModel, user?.Id, GlobalInfo.Channel, request.input.ExternalId, ProductTypeEnum.CreditCard, token);
					if (initialFundResponseDto == null || initialFundResponseDto.Errors.Count > 0)
					{
						output.Last().referenceId = referenceId;
						output.Last().statusCode = StatusCodeEnum.Failure;
						return output;
					}

					output[output.Count - 1] = PrepareOutput4IntegrationProvider(inquiry, provider, referenceId, initialFundResponseDto);

				}
				else if (provider.ProviderTypeId == (int)ProviderTypeEnum.Dashboard)
				{
					List<CreditAssessmentProvidersOutputDto> lst_matchedCreditAssessments =
						await _mediator.Send(new CheckInitialUserElegibilityForProviderQuery(
							provider.Id, user.Id, inquiry.ProductTypeId, inquiry.ExternalId, fundingRequest.Id), token);

					if (lst_matchedCreditAssessments == null || lst_matchedCreditAssessments.Count < 1 || lst_matchedCreditAssessments.Any(item => item.IsEligible == false))
					{
						output.Last().referenceId = referenceId;
						output.Last().statusCode = StatusCodeEnum.Failure;
						//throw new AppException(ExceptionEnum.CreditAssessmentFailed);
						continue;
					}

                    //var calculatorSettings = await _unitOfWork.CalculatorSettings.GetByProviderIdByJobSectorId(provider.Id, (long)(inquiry.JobSectorCode ?? 0), token);
                    var calculatorSettings = await _unitOfWork.CalculatorSettings.GetCalculatorSettingsRecordByAllFactors(provider.Id, (long)inquiry.JobSectorCode, inquiry.BasicMonthlySalary + inquiry.HousingAllowance + inquiry.TransportationAllowance + inquiry.OtherAllowance, user.ClientTypeId, (long?)inquiry.MilitaryRankCode, token);
                    decimal flatRate = calculatorSettings?.Pl_FlatRate ?? 0;

					initialFundResponseDto = ProvidersCalc.DashboardProviderSelectionForInitialFunding(inquiry, provider, initialFundResponseDto, flatRate);
					output[output.Count - 1] = PrepareOutput4DashboardProvider(inquiry, provider, referenceId, initialFundResponseDto);
				}

				FundingResponse fundingResponse = InitFundingResponseEntity(request.input, provider, fundingRequest, referenceId, initialFundResponseDto, Constants.ProductTypeId);

				await _unitOfWork.FundingResponse.AddAsync(fundingResponse, token);
				await _unitOfWork.CompleteAsync(token);
			}

			//_unitOfWork.CommitTran();
			return output.Where(x => x.amountFinancing > 0 && x.providerId > 0).ToList();
		}

		private async Task<FundingRequest> SaveFundingRequestEntity(GetInitialFundingInputDto input, InquiryRequest inquiry, int ProductTypeId, CancellationToken token)
		{
			var fundingRequest = await _unitOfWork.FundingRequest.GetFirstOrDefault(input.ExternalId, input.ClientId, ProductTypeId, token);
			if (fundingRequest == null)
			{
				fundingRequest = Mapper.MapperObject.Mapper.Map<FundingRequest>(input);
				fundingRequest.SetCreditCardData(ProductTypeId, inquiry.Id, _globalInfo.UserId, _globalInfo.UserName, true);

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

		private GetAllInitialFundingOutputDto PrepareOutput4IntegrationProvider(InquiryRequest inquiry, Provider provider, string referenceId, InitialFundingResponseDto result)
		{
			GetAllInitialFundingOutputDto output = Mapper.MapperObject.Mapper.Map<GetAllInitialFundingOutputDto>(result);
			output.referenceId = referenceId; //for testing only 
			output.key = provider.Key;

			output.provider = Mapper.MapperObject.Mapper.Map<GetProviderListOutputSmallDto>(provider);
			output.providerId = provider.Id;

			return output;
		}

		private GetAllInitialFundingOutputDto PrepareOutput4DashboardProvider(InquiryRequest inquiry, Provider provider, string referenceId,
			InitialFundingResponseDto result)
		{
			GetAllInitialFundingOutputDto output = Mapper.MapperObject.Mapper.Map<GetAllInitialFundingOutputDto>(result);
			output.referenceId = referenceId; //for testing only 
			output.amountFinancing = result.AmountFinancing;
			output.maxLimitOfFinancing = result.MaxLimitOfFinancing;
			output.monthlyPayment = result.MonthlyPayment;
			output.flatRate = result.FlatRate;
			output.loanStartDate = result.LoanStartDate;
			output.loanEndDate = result.LoanEndDate;
			output.key = provider.Key;
			output.quotationNo = result.QuotationNo;
			output.statusCode = StatusCodeEnum.Success;

			output.provider = Mapper.MapperObject.Mapper.Map<GetProviderListOutputSmallDto>(provider);
			output.providerId = provider.Id;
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

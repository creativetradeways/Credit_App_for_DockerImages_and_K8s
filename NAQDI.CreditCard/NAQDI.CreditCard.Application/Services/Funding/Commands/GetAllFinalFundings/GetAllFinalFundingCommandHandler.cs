using CREDIT.Application.Calculators;
using CREDIT.Application.Calculators.CreditAssessment.Queries.CheckFinalUserElegibilityForProvider;
using CREDIT.Application.Calculators.CreditAssessment.Queries.CheckUserElegibilityAgainstRac;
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
using CREDIT.Integration.Core.Dto.Integeration.Dakhlee;
using CREDIT.Integration.Core.Dto.Integeration.Simah.InPut;
using CREDIT.Integration.Core.Dto.Integeration.Yakeen.OutPut;
using CREDIT.Integration.Core.Entities.Integeration.Dakhlee;
using CREDIT.Integration.Core.Entities.Integeration.Simah;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.CreditCard.Application.Services.Funding.Commands.GetAllFinalFundings
{
	public class GetAllFinalFundingCommandHandler : IRequestHandler<GetAllFinalFundingCommand, List<GetAllFinalFundingOutputDto>>
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly IYakeenService _yakeenService;
		private readonly IFundingProviderFactory _fundingProviderFactory;
		private readonly IUtilities _utilities;
		private readonly GlobalInfo _globalInfo;
		private readonly IDakhleeService _dakhleeService;
		private readonly IMediator _mediator;
		private readonly ISimahService _simahService;

		public GetAllFinalFundingCommandHandler(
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
		public async Task<List<GetAllFinalFundingOutputDto>> Handle(GetAllFinalFundingCommand request, CancellationToken token)
		{
			var output = new List<GetAllFinalFundingOutputDto>();

			User user = await _unitOfWork.User.GetFirstOrDefault(request.input.ClientId, token);
			if (user == null)
				throw new AppException(ExceptionEnum.UserNotFound);

			var inquiry = await _unitOfWork.InquiryRequest.GetFirstOrDefault(request.input.ExternalId, request.input.ClientId, Constants.ProductTypeId, token);
			if (inquiry == null)
				throw new AppException(ExceptionEnum.InquiryNotFound);

			var yakeenClientOutput = await _yakeenService.SaudiOrNonSaudiByNin(user.ClientId, inquiry.ClientDateOfBirth, token);
			if (yakeenClientOutput.ErrorCode != BaseOutput<YakeenSaudiOrNonSauidiByNinOutPutDTO>.ErrorCodes.Success)
				throw new CREDIT.Auth.Core.Global.AppException(CREDIT.Auth.Core.Enum.AuthExceptionEnum.YakeenClientNotFound);

		SimahClient simahClient = await GetSimahDetails(user, inquiry, token);
		BaseOutput<DakhleeClient> dakhleeoutput = await GetDakhleeData(inquiry, simahClient, token);
		await SaveDakhleeClientIdOnUser(user, dakhleeoutput, token);

		List<Provider> providers = await _unitOfWork.Provider.GetAllAsync(token);
			providers = providers.Where(x => x.IsDeleted == false && x.IsActive).ToList();

			foreach (var provider in providers)
			{
				output.Add(new GetAllFinalFundingOutputDto());
				FundingResponseDto result = null;

				FundingRequest fundingRequest = await SaveFundingRequestEntity(request.input, inquiry, Constants.ProductTypeId, simahClient.Id, dakhleeoutput.Result.Id, token);
				string referenceId = _utilities.GetNewReferenceId();
				FundingRequestDto requestModel = await GenerateFundingRequestDto(user, inquiry, dakhleeoutput, referenceId, provider, token);


				if (provider.ProviderTypeId == (int)ProviderTypeEnum.Integration)
				{
					var fundingProvider = _fundingProviderFactory.Create(provider);
					if (fundingProvider == null)
					{
						output.Last().statusCode = StatusCodeEnum.Failure;
						return output;
						//throw new AppException(ExceptionEnum.ProviderNotFound);
					}

					result = fundingProvider.GetFunding(requestModel, user?.Id, GlobalInfo.Channel, request.input.ExternalId, ProductTypeEnum.CreditCard, token).Result;
					if (result == null || result.Errors.Count != 0)
					{
						output.Last().statusCode = StatusCodeEnum.Failure;
						return output;
					}

					output[output.Count - 1] = PrepareOutput4IntegrationProvider(provider, referenceId, result);

				}
				else if (provider.ProviderTypeId == (int)ProviderTypeEnum.Dashboard)
				{
					List<CreditAssessmentProvidersOutputDto> lst_matchedCreditAssessments =
						await _mediator.Send(new CheckFinalUserElegibilityForProviderQuery(
							provider.Id, user.Id, inquiry.ProductTypeId, inquiry.ExternalId, fundingRequest.Id), token);

					//if (lst_matchedCreditAssessments == null || lst_matchedCreditAssessments.Count < 1 || lst_matchedCreditAssessments.Any(item => item.IsEligible == false))
					if (lst_matchedCreditAssessments == null || lst_matchedCreditAssessments.Count < 1 || lst_matchedCreditAssessments.Any(item => item.IsEligible != true))
					{
						output.Last().referenceId = referenceId;
						output.Last().statusCode = StatusCodeEnum.Failure;
						//throw new AppException(ExceptionEnum.CreditAssessmentFailed);
						return output;
					}

					// RAC Evaluation Check (after Credit Assessment)
					DakhleeResponseModel dakhleeResult = Mapper.MapperObject.Mapper.Map<DakhleeResponseModel>(dakhleeoutput.Result);
					var yakeenUser = await _yakeenService.SaudiOrNonSaudiByNin(user.ClientId, inquiry.ClientDateOfBirth, token);
					if (yakeenUser.ErrorCode == BaseOutput<YakeenSaudiOrNonSauidiByNinOutPutDTO>.ErrorCodes.Success)
					{
						var racEvaluationResult = await _mediator.Send(new CheckUserElegibilityAgainstRacQuery(
							provider.Id, user.Id, inquiry.ProductTypeId, inquiry.ExternalId, fundingRequest.Id,
							simahClient, dakhleeResult, yakeenUser.Result, inquiry), token);

						if (racEvaluationResult == null || !racEvaluationResult.IsEligible)
						{
							output.Last().referenceId = referenceId;
							output.Last().statusCode = StatusCodeEnum.Failure;
							return output; // Provider excluded from results - user doesn't meet RAC criteria
						}
					}

                    //var calculatorSettings = await _unitOfWork.CalculatorSettings.GetByProviderIdByJobSectorId(provider.Id, (long)(inquiry.JobSectorCode ?? 0), token);
                    var calculatorSettings = await _unitOfWork.CalculatorSettings.GetCalculatorSettingsRecordByAllFactors(provider.Id, (long)(inquiry.JobSectorCode ?? 0), inquiry.BasicMonthlySalary + inquiry.HousingAllowance + inquiry.TransportationAllowance + inquiry.OtherAllowance, inquiry.ClientIdType.Id, (long?)inquiry.MilitaryRankCode, token);
                    decimal flatRate = calculatorSettings?.Pl_FlatRate ?? 0;

					result = ProvidersCalc.DashboardProviderSelectionForFunding(inquiry, provider, simahClient, result, dakhleeResult, flatRate);
					output[output.Count - 1] = PrepareOutput4DashboardProvider(inquiry, provider, referenceId, result);
				}

				FundingResponse fundingResponse = InitFundingResponseEntity(inquiry, provider, fundingRequest, referenceId, result, Constants.ProductTypeId, token);

				//FillAttachmentfromfinanceprovider(result, fundingResponse, token);
				//FillAttachmentToUploadByClient(result, fundingResponse);

				await SaveFundingResponse(fundingResponse, token);
				if (fundingResponse.Id < 1)
					throw new AppException(ExceptionEnum.FailedToSavefundingResponse);
                var updatedRow = _unitOfWork.FundingResponse.UpdateFundingResponsePaymentStatus(referenceId, _globalInfo.UserId, false, token);
            }
          
            return output.Where(x => x.amountFinancing > 0 && x.providerId > 0).ToList();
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
				ProductType = 8 // CRC - Credit Card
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

		private FundingResponse InitFundingResponseEntity(InquiryRequest inquiry, Provider provider, FundingRequest fundingRequest, string referenceId, FundingResponseDto result, int productTypeId, CancellationToken token)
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

			fundingResponse.CreditCardsProductTypeId = _unitOfWork.CreditCardsProduct.GetAllAsync(token).Result.FirstOrDefault(x => x.Code == result.CreditCardType).Id;
			var feesTypes = _unitOfWork.FeesType.GetAllAsync(token).Result;
			int i = 0;
			foreach (var item in result.CreditCardFees)
			{
				var feesType = feesTypes.FirstOrDefault(f => f.Code == item.FeesCode);
				if (feesType != null)
				{
					fundingResponse.CreditCardFees.ToList()[i].FeesTypeId = feesType.Id;
				}
				i++;
			}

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

		private static GetAllFinalFundingOutputDto PrepareOutput4IntegrationProvider(Provider provider, string referenceId, FundingResponseDto result)
		{
			GetAllFinalFundingOutputDto output = Mapper.MapperObject.Mapper.Map<GetAllFinalFundingOutputDto>(result);
			output.referenceId = referenceId;
			output.key = provider.Key;

			output.provider = Mapper.MapperObject.Mapper.Map<GetProviderListOutputSmallDto>(provider);
			output.providerId = provider.Id;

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
				fundingRequest.SetCreditCardData(productTypeId, inquiry.Id, _globalInfo.UserId, _globalInfo.UserName, false);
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

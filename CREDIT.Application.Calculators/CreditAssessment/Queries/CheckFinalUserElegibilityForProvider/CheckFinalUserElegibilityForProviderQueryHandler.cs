using MediatR;
using CREDIT.Core.Entities.Providers;
using CREDIT.Core.Global;
using CREDIT.Core.UnitOfWork;
using ExceptionEnum = CREDIT.Core.Enum.ExceptionEnum;
using CREDIT.Core.Enum;
using CREDIT.Core.Entities.Users;
using CREDIT.Integration.Core.Dto.Integeration.Yakeen.OutPut;
using CREDIT.Integration.Core.Dto.IDto;
using CREDIT.Integration.Core.Dto.Integeration.Dakhlee;
using CREDIT.Core;
using CREDIT.Core.Entities.Inquiry;
using CREDIT.Integration.Core.Dto.Integeration.Simah.InPut;
using CREDIT.Integration.Core.Entities.Integeration.Simah;
using CREDIT.Integration.Application.Services.Interfaces;
using CREDIT.Application.DTO.Dto.CreditAssessment.Output;

namespace CREDIT.Application.Calculators.CreditAssessment.Queries.CheckFinalUserElegibilityForProvider
{
    public class CheckFinalUserElegibilityForProviderQueryHandler : IRequestHandler<CheckFinalUserElegibilityForProviderQuery, List<CreditAssessmentProvidersOutputDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IYakeenService _yakeenService;
        private readonly IDakhleeService _dakhleeService;		
        private readonly ISimahService _simahService;
        private readonly GlobalInfo _globalInfo;
        private readonly AppSettingsConfiguration _settings;

		public CheckFinalUserElegibilityForProviderQueryHandler(
			IUnitOfWork unitOfWork,
			IYakeenService yakeenService,
			IDakhleeService dakhleeService,
			ISimahService simahService,
			GlobalInfo globalInfo,
			AppSettingsConfiguration settings)
		{
			_unitOfWork = unitOfWork;
			_yakeenService = yakeenService;
			_dakhleeService = dakhleeService;
			_simahService = simahService;
			_globalInfo = globalInfo;
			_settings = settings;
		}

		public async Task<List<CreditAssessmentProvidersOutputDto>> Handle(CheckFinalUserElegibilityForProviderQuery request, CancellationToken token)
        {
            User user = await GetUser(request, token);
            YakeenSaudiOrNonSauidiByNinOutPutDTO yakeen = await GetYakeen(user, token);
            DakhleeResponseModel dakhlee = await GetDakhlee(token);
            InquiryRequest inquiry = await Inquiry(request, token);
			SimahClient simah = await GetSimahReport(user, inquiry, token); 
			bool isSaudi = _globalInfo.IsSaudi(user.ClientId);

            //List<Provider> lst_dashboardProviders = await _unitOfWork.Provider.GetProvidersByType((int)ProviderTypeEnum.Dashboard, token);
            List<CreditAssessmentProvidersOutputDto> output= await CreditAssessmentProcess.DoTheFinalAssessment(
                request, user, yakeen, dakhlee, simah, inquiry, isSaudi, dakhlee.IsGoverment, _unitOfWork, _globalInfo.UserId, token);
            return output;
        }

        private async Task<InquiryRequest> Inquiry(CheckFinalUserElegibilityForProviderQuery request, CancellationToken token)
        {
            var inquiry = await _unitOfWork.InquiryRequest.GetFirstOrDefault(request.externalId, request.productTypeId, token);
            if (inquiry == null)
                throw new AppException(ExceptionEnum.ItemNotFound);

            return inquiry;
        }

        private async Task<User> GetUser(CheckFinalUserElegibilityForProviderQuery request, CancellationToken token)
        {
            User user = await _unitOfWork.User.FindFirstAsync(x => x.Id == request.userId, token);
            if (user is null)
                throw new AppException(ExceptionEnum.UserNotFound);

            return user;
        }

        private async Task<YakeenSaudiOrNonSauidiByNinOutPutDTO> GetYakeen(User user, CancellationToken token)
        {
            var yakeen = await _yakeenService.SaudiOrNonSaudiByNin(user.ClientId, user.DateOfBirth, token);
            if (yakeen.ErrorCode != BaseOutput<YakeenSaudiOrNonSauidiByNinOutPutDTO>.ErrorCodes.Success)
                throw new CREDIT.Core.Global.AppException(CREDIT.Core.Enum.ExceptionEnum.YakeenClientNotFound);

            return yakeen.Result;
        }

        private async Task<DakhleeResponseModel> GetDakhlee(CancellationToken token)
        {
            BaseOutput<DakhleeResponseModel> dakhleeOutput = new BaseOutput<DakhleeResponseModel>();

            var reqModel = new DakhleeInfoRequestModel
            {
                ClientId = _globalInfo.ClientId,
                DakhleeDataNumberOfDaysToInvalidate = _settings.IntegrationSettings.ElmDataThresholdNumberOfDaysToInvalidate
            };

            dakhleeOutput = await _dakhleeService.GetClientDakhleeData(reqModel, token);
            if (dakhleeOutput.ErrorCode != BaseOutput<DakhleeResponseModel>.ErrorCodes.Success)
                throw new AppException(ExceptionEnum.ElmClientNotFound);

            return dakhleeOutput.Result;
        }

        private async Task<SimahClient> GetSimahReport(User user, InquiryRequest inquiry, CancellationToken token)
        {
			SimahClient SimahReport = null;

			var simahinput = new SimahInputDTO()
			{
				ClientDOB = inquiry?.ClientDateOfBirth,
				ClientId = inquiry?.ClientId,
				TotalMonthlyIncome = inquiry?.BasicMonthlySalary,
				UserId = _globalInfo.UserId,
				Amount = inquiry?.LoanAmount ?? 0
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

	}
}

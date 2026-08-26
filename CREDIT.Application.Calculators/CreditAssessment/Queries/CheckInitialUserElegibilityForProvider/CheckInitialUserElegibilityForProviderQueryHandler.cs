using MediatR;
using CREDIT.Application.DTO.Dto.Providers.Output;
using CREDIT.Core.Entities.Providers;
using CREDIT.Core.Global;
using CREDIT.Core.UnitOfWork;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ExceptionEnum = CREDIT.Core.Enum.ExceptionEnum;
using CREDIT.Core.Enum;
using CREDIT.Core.Entities.Users;
using CREDIT.Integration.Core.Entities.Integeration.Yakeen;
using CREDIT.Integration.Core.Dto.Integeration.Yakeen.OutPut;
using CREDIT.Integration.Application.Services;
using CREDIT.Integration.Core.Dto.IDto;
using CREDIT.Integration.Core.Dto.Integeration.Dakhlee;
using CREDIT.Core;
using CREDIT.Core.Entities.Lookups;
using System;
using CREDIT.Core.Utilities;
using CREDIT.Core.Entities.Inquiry;
using System.Globalization;
using CREDIT.Core.Dto.NQDI.Provider;
using CREDIT.Integration.Infrastructure.UnitOfWork;
using CREDIT.Integration.Core.Dto.Integeration.Simah.InPut;
using CREDIT.Integration.Core.Entities.Integeration.Simah;
using CREDIT.Integration.Application.Services.Interfaces;
using CREDIT.Application.DTO.Dto.CreditAssessment.Output;

namespace CREDIT.Application.Calculators.CreditAssessment.Queries.CheckInitialUserElegibilityForProvider
{
    public class CheckInitialUserElegibilityForProviderQueryHandler : IRequestHandler<CheckInitialUserElegibilityForProviderQuery, List<CreditAssessmentProvidersOutputDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IYakeenService _yakeenService;
        private readonly IDakhleeService _dakhleeService;
		private readonly ISimahService _simahService;
		private readonly GlobalInfo _globalInfo;
        private readonly AppSettingsConfiguration _settings;

		public CheckInitialUserElegibilityForProviderQueryHandler(
			IUnitOfWork unitOfWork,
			IYakeenService yakeenService,
			IDakhleeService dakhleeService,
			GlobalInfo globalInfo,
			AppSettingsConfiguration settings,
			ISimahService simahService)
		{
			_unitOfWork = unitOfWork;
			_yakeenService = yakeenService;
			_dakhleeService = dakhleeService;
			_globalInfo = globalInfo;
			_settings = settings;
			_simahService = simahService;
		}

		public async Task<List<CreditAssessmentProvidersOutputDto>> Handle(CheckInitialUserElegibilityForProviderQuery request, CancellationToken token)
        {
            User user = await GetUser(request, token);
            YakeenSaudiOrNonSauidiByNinOutPutDTO yakeen = await GetYakeen(user, token);
            InquiryRequest inquiry = await Inquiry(request, token);
			
			bool isGovernment = inquiry.JobSector.IsGovernment;
            bool isSaudi = _globalInfo.IsSaudi(user.ClientId);
            //List<Provider> lst_dashboardProviders = await _unitOfWork.Provider.GetProvidersByType((int)ProviderTypeEnum.Dashboard, token);
            return await CreditAssessmentProcess.DoTheInitialAssessment(request, user, yakeen, inquiry, isGovernment, isSaudi , _unitOfWork, _globalInfo.UserId, token);
        }

        private async Task<InquiryRequest> Inquiry(CheckInitialUserElegibilityForProviderQuery request, CancellationToken token)
        {
            var inquiry = await _unitOfWork.InquiryRequest.GetFirstOrDefault(request.externalId, request.productTypeId, token);
            if (inquiry == null)
                throw new AppException(ExceptionEnum.ItemNotFound);

            return inquiry;
        }

        private async Task<User> GetUser(CheckInitialUserElegibilityForProviderQuery request, CancellationToken token)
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
	}
}

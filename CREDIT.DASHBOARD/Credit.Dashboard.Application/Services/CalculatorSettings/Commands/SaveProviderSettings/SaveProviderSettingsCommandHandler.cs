using System;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Auth.Infrastructure.Identity;
using CREDIT.Core.Dto.NQDI.Provider;
using CREDIT.Core.Enum;
using CREDIT.Core.Global;
using CREDIT.Core.UnitOfWork;
using CREDIT.Dashboard.Application;
using MediatR;
using System.Linq;
using CREDIT.Core.Entities.Providers;

namespace Credit.Dashboard.Application.Services.CreditAssessments.Commands
{
	public class SaveProviderSettingsCommandHandler : IRequestHandler<SaveProviderSettingsCommand, bool>
	{
		private readonly GlobalInfo _globalInfo;
		private readonly IUnitOfWork _unitOfWork;
		private readonly IProviderUserManager _userManager;

		public SaveProviderSettingsCommandHandler(GlobalInfo globalInfo, IUnitOfWork unitOfWork, IProviderUserManager userManager)
		{
			_globalInfo = globalInfo;
			_unitOfWork = unitOfWork;
			_userManager = userManager;
		}
		public async Task<bool> Handle(SaveProviderSettingsCommand request, CancellationToken token)
		{
            var loggedInUser = await _userManager.GetProviderUserByUserId(_globalInfo.UserId) ?? throw new AppException(ExceptionEnum.UserNotLoggedIn);

            if (!loggedInUser.ProviderId.HasValue)
                throw new AppException(ExceptionEnum.ProviderIdIsRequired);

            if (_globalInfo.UserTypeId != Constants.ProviderAdminUser)
                throw new AppException(ExceptionEnum.UserMustBeAdmin);       

            var calculatorSettings = new CREDIT.Core.Entities.Providers.CalculatorSettings
            {
                CreateDate = DateTime.Now,
                CreateUser = _globalInfo.UserId,
                ProviderId = loggedInUser.ProviderId.Value,
                Pl_FlatRate = request.request.Pl_FlatRate ?? 0,
                Al_FlatRate = request.request.Al_FlatRate ?? 0,
                Ml_FlatRate = request.request.Ml_FlatRate ?? 0,
                JobSectorId = request.request.JobSectorId,
                FromSalaryRange = request.request.FromSalaryRange,
                ToSalaryRange = request.request.ToSalaryRange,
                ClientTypeId = request.request.ClientTypeId,
            };

            if (request.request.CalculatorSettingMilitaryJobTitleIds != null && request.request.CalculatorSettingMilitaryJobTitleIds.Any())
            {
                var militaryTitles = await _unitOfWork.MilitaryJobTitle.GetByIdsAsync(request.request.CalculatorSettingMilitaryJobTitleIds, token);

                if (militaryTitles.Any())
                {
                    calculatorSettings.CalculatorSettingsMilitaryJobTitles = militaryTitles
                        .Select(militaryTitle => new CalculatorSettingsMilitaryJobTitles
                        {
                            MilitaryJobTitleId = militaryTitle.Id,
                            MilitaryJobTitle = militaryTitle
                        })
                        .ToList();
                }
            }

            if (await _unitOfWork.CalculatorSettings.IsDuplicateCalculatorSettings(calculatorSettings, token))
            {
                throw new AppException(ExceptionEnum.RecordAlreadyExist);
            }

            await _unitOfWork.CalculatorSettings.AddAsync(calculatorSettings, token);
            await _unitOfWork.CompleteAsync(token);

            return true;
           
        }

        //private bool ValidateData(CalculatorSettingsDto request, CancellationToken token)
        //{
        //    return request.Pl_FlatRate > 0 && request.Al_FlatRate > 0 && request.Ml_FlatRate > 0;
        //}
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Application.DTO.Dto.CreditAssessment;
using CREDIT.Auth.Infrastructure.Identity;
using CREDIT.Auth.Infrastructure.Migrations;
using CREDIT.Core.Dto.NQDI.Provider;
using CREDIT.Core.Entities.Lookups;
using CREDIT.Core.Entities.Providers;
using CREDIT.Core.Enum;
using CREDIT.Core.Global;
using CREDIT.Core.UnitOfWork;
using CREDIT.Dashboard.Application;
using MediatR;

namespace Credit.Dashboard.Application.Services.CreditAssessments.Commands
{
    public class UpdateProviderSettingsCommandHandler : IRequestHandler<UpdateProviderSettingsCommand, bool>
    {
        private readonly GlobalInfo _globalInfo;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IProviderUserManager _userManager;

        public UpdateProviderSettingsCommandHandler(GlobalInfo globalInfo, IUnitOfWork unitOfWork, IProviderUserManager userManager)
        {
            _globalInfo = globalInfo;
            _unitOfWork = unitOfWork;
            _userManager = userManager;
        }
        public async Task<bool> Handle(UpdateProviderSettingsCommand request, CancellationToken token)
        {
            var loggedInUser = await _userManager.GetProviderUserByUserId(_globalInfo.UserId) ?? throw new AppException(ExceptionEnum.UserNotLoggedIn);

            if (!loggedInUser.ProviderId.HasValue)
                throw new AppException(ExceptionEnum.ProviderIdIsRequired);

            if (_globalInfo.UserTypeId != Constants.ProviderAdminUser)
                throw new AppException(ExceptionEnum.UserMustBeAdmin);


            var calculatorSettings = await _unitOfWork.CalculatorSettings.GetCalculatorSettingsRecordById(request.request.Id, token);

            if (calculatorSettings == null)
            {
                throw new AppException(ExceptionEnum.RecordNotExist);
            }

            calculatorSettings.Pl_FlatRate = request.request.Pl_FlatRate ?? 0;
            calculatorSettings.Al_FlatRate = request.request.Al_FlatRate ?? 0;
            calculatorSettings.Ml_FlatRate = request.request.Ml_FlatRate ?? 0;
            calculatorSettings.JobSectorId = request.request.JobSectorId;
            calculatorSettings.FromSalaryRange = request.request.FromSalaryRange;
            calculatorSettings.ToSalaryRange = request.request.ToSalaryRange;
            calculatorSettings.ClientTypeId = request.request.ClientTypeId;

            calculatorSettings.CalculatorSettingsMilitaryJobTitles.Clear();

            if (request.request.CalculatorSettingMilitaryJobTitleIds != null && request.request.CalculatorSettingMilitaryJobTitleIds.Any())
            {
                var militaryTitles = await _unitOfWork.MilitaryJobTitle.GetByIdsAsync(request.request.CalculatorSettingMilitaryJobTitleIds, token);

                calculatorSettings.CalculatorSettingsMilitaryJobTitles = militaryTitles
                    .Select(militaryTitle => new CalculatorSettingsMilitaryJobTitles
                    {
                        CalculatorSettingId = calculatorSettings.Id,
                        MilitaryJobTitleId = militaryTitle.Id
                    })
                    .ToList();
            }

            if (await _unitOfWork.CalculatorSettings.IsDuplicateCalculatorSettings(calculatorSettings, token))
            {
                throw new AppException(ExceptionEnum.RecordAlreadyExist);
            }

            await _unitOfWork.CalculatorSettings.UpdateAsync(calculatorSettings, token);
            await _unitOfWork.CompleteAsync(token);

            return true;

        }

        //private bool ValidateData(CalculatorSettingsDto request, CancellationToken token)
        //{
        //    return request.Pl_FlatRate > 0 && request.Al_FlatRate > 0 && request.Ml_FlatRate > 0;
        //}
    }
}

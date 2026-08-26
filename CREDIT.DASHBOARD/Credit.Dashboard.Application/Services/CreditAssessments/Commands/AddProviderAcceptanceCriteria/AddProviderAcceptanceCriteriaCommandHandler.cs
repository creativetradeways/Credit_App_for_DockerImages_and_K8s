using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Auth.Infrastructure.Identity;
using CREDIT.Core.Entities.Providers;
using CREDIT.Core.Enum;
using CREDIT.Core.Global;
using CREDIT.Core.UnitOfWork;
using CREDIT.Dashboard.Application;
using MediatR;

namespace Credit.Dashboard.Application.Services.CreditAssessments.Commands
{
    public class AddProviderAcceptanceCriteriaCommandHandler : IRequestHandler<AddProviderAcceptanceCriteriaCommand, bool>
    {
        private readonly GlobalInfo _globalInfo;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IProviderUserManager _userManager;

        public AddProviderAcceptanceCriteriaCommandHandler(GlobalInfo globalInfo, IUnitOfWork unitOfWork, IProviderUserManager userManager)
        {
            _globalInfo = globalInfo;
            _unitOfWork = unitOfWork;
            _userManager = userManager;
        }

        public async Task<bool> Handle(AddProviderAcceptanceCriteriaCommand request, CancellationToken token)
        {

            var loggedInUser = await _userManager.GetProviderUserByUserId(_globalInfo.UserId) ?? throw new AppException(ExceptionEnum.UserNotLoggedIn);
            if (!loggedInUser.ProviderId.HasValue)
                throw new AppException(ExceptionEnum.ProviderIdIsRequired);

            if (_globalInfo.UserTypeId != Constants.ProviderAdminUser)
                throw new AppException(ExceptionEnum.UserMustBeAdmin);

            var provider = await _unitOfWork.Provider.GetById(loggedInUser.ProviderId.Value, token);
            if (provider == null || loggedInUser.ProviderId.Value != provider.Id)
                throw new AppException(ExceptionEnum.ModelNotValid);

            if (request.request.ProductTypeId.HasValue)
            {
                var productType = await _unitOfWork.ProductType.GetProductByIdAsync(request.request.ProductTypeId.Value, token);
                if (productType == null)
                    throw new AppException(ExceptionEnum.ModelNotValid);
            }

            if (request.request.ClientIdTypeId.HasValue)
            {
                var clientId = await _unitOfWork.ClientIdType.GetClientByIdAsync(request.request.ClientIdTypeId.Value, token);
                if (clientId == null)
                    throw new AppException(ExceptionEnum.ModelNotValid);
            }

            if (request.request.MinAgeYears.HasValue && request.request.MaxAgeYears.HasValue && request.request.MinAgeYears > request.request.MaxAgeYears)
                throw new AppException(ExceptionEnum.ModelNotValid);

            if (request.request.MinLoanAmount.HasValue && request.request.MaxLoanAmount.HasValue && request.request.MinLoanAmount > request.request.MaxLoanAmount)
                throw new AppException(ExceptionEnum.ModelNotValid);

            var creditAssessment = new CreditAssessment
            {
                NameAr = request.request.NameAr,
                NameEn = request.request.NameEn,
                ProviderId = loggedInUser.ProviderId.Value,
                ProductTypeId = request.request.ProductTypeId.Value,
                IsSaudi = request.request.ClientIdTypeId == 1,
                ClientIdTypeId = request.request.ClientIdTypeId.Value,
                MinLoanAmount = request.request.MinLoanAmount.Value,
                MaxLoanAmount = request.request.MaxLoanAmount.Value,
                MinSalary = request.request.MinSalary.Value,
                MinFinancingPeriodMonths = request.request.MinFinancingPeriodMonths.Value,
                MaxFinancingPeriodMonths = request.request.MaxFinancingPeriodMonths.Value,
                //DPR = request.request.DPR.Value,
                MinAgeYears = request.request.MinAgeYears.Value,
                MaxAgeYears = request.request.MaxAgeYears.Value,
                MinWorkingMonths = request.request.MinWorkingMonths.Value,
                IsSupportedFinance = request.request.IsSupportedFinance,
                IsEmployerAccreditedWithBank = request.request.IsEmployerAccreditedWithBank
                //MinSimahScore = request.request.MinSimahScore.Value
            };

            if (request.request.CreditAssessmentJobSectorIds != null && request.request.CreditAssessmentJobSectorIds.Any())
            {
                var jobSectors = await _unitOfWork.JobSectors.GetByIdsAsync(request.request.CreditAssessmentJobSectorIds, token);
                if (jobSectors.Any())
                {
                    creditAssessment.CreditAssessmentJobSectors = jobSectors
                        .Select(jobSector => new CreditAssessmentJobSector
                        {
                            //ProviderId = loggedInUser.ProviderId.Value,
                            JobSectorId = jobSector.Id,
                            JobSector = jobSector
                        }).ToList();
                }
            }

            if (request.request.CreditAssessmentMilitaryJobTitleIds != null && request.request.CreditAssessmentMilitaryJobTitleIds.Any())
            {
                var militaryTitles = await _unitOfWork.MilitaryJobTitle.GetByIdsAsync(request.request.CreditAssessmentMilitaryJobTitleIds, token);
                if (militaryTitles.Any())
                {
                    creditAssessment.CreditAssessmentMilitaryJobTitles = militaryTitles
                        .Select(militaryTitle => new CreditAssessmentMilitaryJobTitles
                        {
                            MilitaryJobTitleId = militaryTitle.Id,
                            MilitaryJobTitle = militaryTitle
                        }).ToList();
                }
            }

            if (await _unitOfWork.CreditAssessment.IsDuplicateCreditAssessmentAsync(creditAssessment, true, token))
                throw new AppException(ExceptionEnum.RecordAlreadyExist);

            await _unitOfWork.CreditAssessment.AddAsync(creditAssessment, token);
            await _unitOfWork.CompleteAsync(token);

            return true;
        }
    }
}

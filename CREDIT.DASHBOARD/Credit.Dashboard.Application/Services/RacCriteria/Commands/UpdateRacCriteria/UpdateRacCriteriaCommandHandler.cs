using CREDIT.Core.Entities.Providers;
using CREDIT.Core.Enum;
using CREDIT.Core.Global;
using CREDIT.Core.UnitOfWork;
using MediatR;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Dashboard.Application;
using CREDIT.Auth.Infrastructure.Identity;
using Newtonsoft.Json;
using CREDIT.Application.DTO.Dto.RacCriteria.Input;

namespace Credit.Dashboard.Application.Services.RacCriteria.Commands.UpdateRacCriteria
{
    public class UpdateRacCriteriaCommandHandler : IRequestHandler<UpdateRacCriteriaCommand, bool>
    {
        private readonly GlobalInfo _globalInfo;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IProviderUserManager _userManager;

        public UpdateRacCriteriaCommandHandler(GlobalInfo globalInfo, IUnitOfWork unitOfWork, IProviderUserManager userManager)
        {
            _globalInfo = globalInfo;
            _unitOfWork = unitOfWork;
            _userManager = userManager;
        }

        public async Task<bool> Handle(UpdateRacCriteriaCommand request, CancellationToken token)
        {
            var loggedInUser = await _userManager.GetProviderUserByUserId(_globalInfo.UserId) ?? throw new AppException(ExceptionEnum.UserNotLoggedIn);
            if (!loggedInUser.ProviderId.HasValue)
                throw new AppException(ExceptionEnum.ProviderIdIsRequired);

            if (_globalInfo.UserTypeId != Constants.ProviderAdminUser)
                throw new AppException(ExceptionEnum.UserMustBeAdmin);

            var racCriteria = await _unitOfWork.RacCriteria.GetByIdAsync(request.id, token);
            if (racCriteria == null || racCriteria.IsDeleted)
                throw new AppException(ExceptionEnum.ItemNotFound);

            if (racCriteria.ProviderId != loggedInUser.ProviderId.Value)
                throw new AppException(ExceptionEnum.ModelNotValid);

            // Validate ProductType
            if (request.request.ProductTypeId.HasValue)
            {
                var productType = await _unitOfWork.ProductType.GetProductByIdAsync(request.request.ProductTypeId.Value, token);
                if (productType == null)
                    throw new AppException(ExceptionEnum.ModelNotValid);
            }

            // Validate JobSector
            if (request.request.JobSectorId.HasValue)
            {
                var jobSector = await _unitOfWork.JobSectors.FindFirstAsync(x => x.Id == request.request.JobSectorId.Value, token);
                if (jobSector == null)
                    throw new AppException(ExceptionEnum.ModelNotValid);
            }

            // Create version snapshot before updating
            var versionSnapshot = JsonConvert.SerializeObject(new
            {
                racCriteria.ProviderId,
                racCriteria.JobSectorId,
                racCriteria.IsSaudi,
                racCriteria.ProductTypeId,
                racCriteria.LengthOfServiceMonths,
                racCriteria.MinSalary,
                racCriteria.BasicToGrossPercentage,
                racCriteria.MaxFinanceAmountRules,
                racCriteria.DelinquencyRules,
                racCriteria.ChequesAllowed,
                racCriteria.MaxReturnedChequesAllowed,
                racCriteria.CourtCasesAllowed,
                racCriteria.MaxActiveCourtCases,
                racCriteria.WriteOffAmount,
                racCriteria.MinCreditScore,
                racCriteria.Version,
                racCriteria.IsActive
            });

            var newVersion = new RacCriteriaVersion
            {
                RacCriteriaId = racCriteria.Id,
                VersionNumber = racCriteria.Version,
                CriteriaSnapshot = versionSnapshot
            };

            await _unitOfWork.RacCriteriaVersion.AddAsync(newVersion, token);

            // Serialize complex fields to JSON
            string maxFinanceAmountRulesJson = null;
            if (request.request.MaxFinanceAmountRules != null && request.request.MaxFinanceAmountRules.Any())
            {
                maxFinanceAmountRulesJson = JsonConvert.SerializeObject(request.request.MaxFinanceAmountRules);
            }

            string delinquencyRulesJson = null;
            if (request.request.DelinquencyRules != null && request.request.DelinquencyRules.Any())
            {
                delinquencyRulesJson = JsonConvert.SerializeObject(request.request.DelinquencyRules);
            }

            // Update fields
            if (request.request.JobSectorId.HasValue)
                racCriteria.JobSectorId = request.request.JobSectorId.Value;
            if (request.request.IsSaudi.HasValue)
                racCriteria.IsSaudi = request.request.IsSaudi.Value;
            if (request.request.ProductTypeId.HasValue)
                racCriteria.ProductTypeId = request.request.ProductTypeId.Value;

            racCriteria.LengthOfServiceMonths = request.request.LengthOfServiceMonths;
            racCriteria.MinSalary = request.request.MinSalary;
            racCriteria.BasicToGrossPercentage = request.request.BasicToGrossPercentage;
            racCriteria.MaxFinanceAmountRules = maxFinanceAmountRulesJson;
            racCriteria.DelinquencyRules = delinquencyRulesJson;
            if (request.request.ChequesAllowed.HasValue)
                racCriteria.ChequesAllowed = request.request.ChequesAllowed.Value;
            racCriteria.MaxReturnedChequesAllowed = request.request.MaxReturnedChequesAllowed;
            if (request.request.CourtCasesAllowed.HasValue)
                racCriteria.CourtCasesAllowed = request.request.CourtCasesAllowed.Value;
            racCriteria.MaxActiveCourtCases = request.request.MaxActiveCourtCases;
            racCriteria.WriteOffAmount = request.request.WriteOffAmount;
            racCriteria.MinCreditScore = request.request.MinCreditScore;
            racCriteria.MilitaryJobTitleId = request.request.MilitaryRankCode??0;

            // Increment version
            racCriteria.Version++;

            // Check for duplicates
            if (await _unitOfWork.RacCriteria.IsDuplicateRacCriteriaAsync(racCriteria, false, token))
                throw new AppException(ExceptionEnum.RecordAlreadyExist);

            await _unitOfWork.RacCriteria.UpdateAsync(racCriteria, token);
            await _unitOfWork.CompleteAsync(token);

            return true;
        }
    }
}


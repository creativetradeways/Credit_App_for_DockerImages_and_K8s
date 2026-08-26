using CREDIT.Auth.Infrastructure.Identity;
using CREDIT.Core.Enum;
using CREDIT.Core.Global;
using CREDIT.Core.UnitOfWork;
using MediatR;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Dashboard.Application;
using CREDIT.Application.DTO.Dto.RacCriteria.Output;
using Newtonsoft.Json;
using CREDIT.Application.DTO.Dto.RacCriteria.Input;

namespace Credit.Dashboard.Application.Services.RacCriteria.Queries.GetRacCriteriaById
{
    public class GetRacCriteriaByIdQueryHandler : IRequestHandler<GetRacCriteriaByIdQuery, RacCriteriaOutput>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly GlobalInfo _globalInfo;
        private readonly IProviderUserManager _userManager;

        public GetRacCriteriaByIdQueryHandler(IUnitOfWork unitOfWork, GlobalInfo globalInfo, IProviderUserManager userManager)
        {
            _unitOfWork = unitOfWork;
            _globalInfo = globalInfo;
            _userManager = userManager;
        }

        public async Task<RacCriteriaOutput> Handle(GetRacCriteriaByIdQuery request, CancellationToken token)
        {
            var loggedInUser = await _userManager.GetProviderUserByUserId(_globalInfo.UserId) ?? throw new AppException(ExceptionEnum.UserNotLoggedIn);
            if (!loggedInUser.ProviderId.HasValue)
                throw new AppException(ExceptionEnum.ProviderIdIsRequired);

            var racCriteria = await _unitOfWork.RacCriteria.GetByIdAsync(request.id, token);
            if (racCriteria == null || racCriteria.IsDeleted)
                throw new AppException(ExceptionEnum.ItemNotFound);

            if (racCriteria.ProviderId != loggedInUser.ProviderId.Value)
                throw new AppException(ExceptionEnum.ModelNotValid);

            return MapToOutput(racCriteria);
        }

        private RacCriteriaOutput MapToOutput(CREDIT.Core.Entities.Providers.RacCriteria racCriteria)
        {
            var output = new RacCriteriaOutput
            {
                Id = racCriteria.Id,
                ProviderId = racCriteria.ProviderId,
                ProviderName = racCriteria.Provider?.NameEn ?? racCriteria.Provider?.NameAr,
                JobSectorId = racCriteria.JobSectorId,
                JobSectorName = racCriteria.JobSector?.NameEn ?? racCriteria.JobSector?.NameAr,
                IsSaudi = racCriteria.IsSaudi,
                ProductTypeId = racCriteria.ProductTypeId,
                ProductTypeName = racCriteria.ProductType?.NameEn ?? racCriteria.ProductType?.NameAr,
                LengthOfServiceMonths = racCriteria.LengthOfServiceMonths,
                MinSalary = racCriteria.MinSalary,
                BasicToGrossPercentage = racCriteria.BasicToGrossPercentage,
                ChequesAllowed = racCriteria.ChequesAllowed,
                MaxReturnedChequesAllowed = racCriteria.MaxReturnedChequesAllowed,
                CourtCasesAllowed = racCriteria.CourtCasesAllowed,
                MaxActiveCourtCases = racCriteria.MaxActiveCourtCases,
                WriteOffAmount = racCriteria.WriteOffAmount,
                MinCreditScore = racCriteria.MinCreditScore,
                Version = racCriteria.Version,
                IsActive = racCriteria.IsActive,
                MilitaryJobTitleId=racCriteria.MilitaryJobTitleId
            };

            // Deserialize JSON fields
            if (!string.IsNullOrEmpty(racCriteria.MaxFinanceAmountRules))
            {
                output.MaxFinanceAmountRules = JsonConvert.DeserializeObject<System.Collections.Generic.List<MaxFinanceAmountRuleOutput>>(racCriteria.MaxFinanceAmountRules);
            }

            if (!string.IsNullOrEmpty(racCriteria.DelinquencyRules))
            {
                output.DelinquencyRules = JsonConvert.DeserializeObject<System.Collections.Generic.List<DelinquencyRuleOutput>>(racCriteria.DelinquencyRules);
            }

            return output;
        }
    }
}

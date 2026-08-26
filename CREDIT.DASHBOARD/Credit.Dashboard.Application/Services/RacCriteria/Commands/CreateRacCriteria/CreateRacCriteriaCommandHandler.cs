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

namespace Credit.Dashboard.Application.Services.RacCriteria.Commands.CreateRacCriteria
{
    public class CreateRacCriteriaCommandHandler : IRequestHandler<CreateRacCriteriaCommand, long>
    {
        private readonly GlobalInfo _globalInfo;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IProviderUserManager _userManager;

        public CreateRacCriteriaCommandHandler(GlobalInfo globalInfo, IUnitOfWork unitOfWork, IProviderUserManager userManager)
        {
            _globalInfo = globalInfo;
            _unitOfWork = unitOfWork;
            _userManager = userManager;
        }

        public async Task<long> Handle(CreateRacCriteriaCommand request, CancellationToken token)
        {
            var loggedInUser = await _userManager.GetProviderUserByUserId(_globalInfo.UserId) ?? throw new AppException(ExceptionEnum.UserNotLoggedIn);
            if (!loggedInUser.ProviderId.HasValue)
                throw new AppException(ExceptionEnum.ProviderIdIsRequired);

            if (_globalInfo.UserTypeId != Constants.ProviderAdminUser)
                throw new AppException(ExceptionEnum.UserMustBeAdmin);

            var provider = await _unitOfWork.Provider.GetById(loggedInUser.ProviderId.Value, token);
            if (provider == null || loggedInUser.ProviderId.Value != provider.Id)
                throw new AppException(ExceptionEnum.ModelNotValid);

            // Validate ProductType
            if (!request.request.ProductTypeId.HasValue)
                throw new AppException(ExceptionEnum.ModelNotValid);
            
            var productType = await _unitOfWork.ProductType.GetProductByIdAsync(request.request.ProductTypeId.Value, token);
            if (productType == null)
                throw new AppException(ExceptionEnum.ModelNotValid);

            // Validate JobSector
            if (!request.request.JobSectorId.HasValue)
                throw new AppException(ExceptionEnum.ModelNotValid);
            
            var jobSector = await _unitOfWork.JobSectors.FindFirstAsync(x => x.Id == request.request.JobSectorId.Value, token);
            if (jobSector == null)
                throw new AppException(ExceptionEnum.ModelNotValid);

            // Validate IsSaudi
            if (!request.request.IsSaudi.HasValue)
                throw new AppException(ExceptionEnum.ModelNotValid);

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

            var racCriteria = new CREDIT.Core.Entities.Providers.RacCriteria
			{
                ProviderId = loggedInUser.ProviderId.Value,
                JobSectorId = request.request.JobSectorId.Value,
                IsSaudi = request.request.IsSaudi.Value,
                ProductTypeId = request.request.ProductTypeId.Value,
                LengthOfServiceMonths = request.request.LengthOfServiceMonths,
                MinSalary = request.request.MinSalary,
                BasicToGrossPercentage = request.request.BasicToGrossPercentage,
                MaxFinanceAmountRules = maxFinanceAmountRulesJson,
                DelinquencyRules = delinquencyRulesJson,
                ChequesAllowed = request.request.ChequesAllowed ?? false,
                MaxReturnedChequesAllowed = request.request.MaxReturnedChequesAllowed,
                CourtCasesAllowed = request.request.CourtCasesAllowed ?? false,
                MaxActiveCourtCases = request.request.MaxActiveCourtCases,
                WriteOffAmount = request.request.WriteOffAmount,
                MinCreditScore = request.request.MinCreditScore,
                Version = 1,
                IsActive = true,
                MilitaryJobTitleId=request.request.MilitaryRankCode??0
            };

            // Check for duplicates
            if (await _unitOfWork.RacCriteria.IsDuplicateRacCriteriaAsync(racCriteria, true, token))
                throw new AppException(ExceptionEnum.RecordAlreadyExist);

            await _unitOfWork.RacCriteria.AddAsync(racCriteria, token);
            await _unitOfWork.CompleteAsync(token);

            return racCriteria.Id;
        }
    }
}


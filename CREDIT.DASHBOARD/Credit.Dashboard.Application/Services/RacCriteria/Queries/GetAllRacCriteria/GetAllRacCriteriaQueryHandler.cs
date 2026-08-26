using CREDIT.Auth.Infrastructure.Identity;
using CREDIT.Core.Dto;
using CREDIT.Core.Enum;
using CREDIT.Core.Global;
using CREDIT.Core.UnitOfWork;
using MediatR;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Dashboard.Application;
using CREDIT.Application.DTO.Dto.RacCriteria.Output;

namespace Credit.Dashboard.Application.Services.RacCriteria.Queries.GetAllRacCriteria
{
    public class GetAllRacCriteriaQueryHandler : IRequestHandler<GetAllRacCriteriaQuery, PagingOutput<RacCriteriaListOutput>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly GlobalInfo _globalInfo;
        private readonly IProviderUserManager _userManager;

        public GetAllRacCriteriaQueryHandler(IUnitOfWork unitOfWork, GlobalInfo globalInfo, IProviderUserManager userManager)
        {
            _unitOfWork = unitOfWork;
            _globalInfo = globalInfo;
            _userManager = userManager;
        }

        public async Task<PagingOutput<RacCriteriaListOutput>> Handle(GetAllRacCriteriaQuery request, CancellationToken token)
        {
            var loggedInUser = await _userManager.GetProviderUserByUserId(_globalInfo.UserId) ?? throw new AppException(ExceptionEnum.UserNotLoggedIn);
            if (!loggedInUser.ProviderId.HasValue)
                throw new AppException(ExceptionEnum.ProviderIdIsRequired);

            var allCriteria = await _unitOfWork.RacCriteria.GetAllByProviderAsync(loggedInUser.ProviderId.Value, token);
            var totalCount = allCriteria.Count;

            var pagedCriteria = allCriteria
                .Skip((request.pageNumber - 1) * request.pageSize)
                .Take(request.pageSize)
                .ToList();

            var result = pagedCriteria.Select(rc => new RacCriteriaListOutput
            {
                Id = rc.Id,
                JobSectorId = rc.JobSectorId,
                JobSectorName = rc.JobSector?.NameEn ?? rc.JobSector?.NameAr,
                IsSaudi = rc.IsSaudi,
                ProductTypeId = rc.ProductTypeId,
                ProductTypeName = rc.ProductType?.NameEn ?? rc.ProductType?.NameAr,
                LengthOfServiceMonths = rc.LengthOfServiceMonths,
                MinSalary = rc.MinSalary,
                BasicToGrossPercentage = rc.BasicToGrossPercentage,
                ChequesAllowed = rc.ChequesAllowed,
                CourtCasesAllowed = rc.CourtCasesAllowed,
                WriteOffAmount = rc.WriteOffAmount,
                MinCreditScore = rc.MinCreditScore,
                Version = rc.Version,
                IsActive = rc.IsActive
            }).ToList();

            return new PagingOutput<RacCriteriaListOutput>
            {
                Total = totalCount,
                Result = result
            };
        }
    }
}


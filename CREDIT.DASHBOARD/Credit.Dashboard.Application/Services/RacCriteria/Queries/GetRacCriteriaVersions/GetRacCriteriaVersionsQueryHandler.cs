using CREDIT.Auth.Infrastructure.Identity;
using CREDIT.Core.Entities.Providers;
using CREDIT.Core.Enum;
using CREDIT.Core.Global;
using CREDIT.Core.UnitOfWork;
using MediatR;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Dashboard.Application;

namespace Credit.Dashboard.Application.Services.RacCriteria.Queries.GetRacCriteriaVersions
{
    public class GetRacCriteriaVersionsQueryHandler : IRequestHandler<GetRacCriteriaVersionsQuery, List<RacCriteriaVersion>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly GlobalInfo _globalInfo;
        private readonly IProviderUserManager _userManager;

        public GetRacCriteriaVersionsQueryHandler(IUnitOfWork unitOfWork, GlobalInfo globalInfo, IProviderUserManager userManager)
        {
            _unitOfWork = unitOfWork;
            _globalInfo = globalInfo;
            _userManager = userManager;
        }

        public async Task<List<RacCriteriaVersion>> Handle(GetRacCriteriaVersionsQuery request, CancellationToken token)
        {
            var loggedInUser = await _userManager.GetProviderUserByUserId(_globalInfo.UserId) ?? throw new AppException(ExceptionEnum.UserNotLoggedIn);
            if (!loggedInUser.ProviderId.HasValue)
                throw new AppException(ExceptionEnum.ProviderIdIsRequired);

            var racCriteria = await _unitOfWork.RacCriteria.GetByIdAsync(request.racCriteriaId, token);
            if (racCriteria == null || racCriteria.IsDeleted)
                throw new AppException(ExceptionEnum.ItemNotFound);

            if (racCriteria.ProviderId != loggedInUser.ProviderId.Value)
                throw new AppException(ExceptionEnum.ModelNotValid);

            var versions = await _unitOfWork.RacCriteriaVersion.GetVersionsByRacCriteriaIdAsync(request.racCriteriaId, token);
            return versions;
        }
    }
}

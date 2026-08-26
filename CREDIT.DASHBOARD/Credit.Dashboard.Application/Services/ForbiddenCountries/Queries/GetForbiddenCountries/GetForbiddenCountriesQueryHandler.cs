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
using CREDIT.Auth.Infrastructure.Identity;
using CREDIT.Dashboard.Application;
using CREDIT.Application.DTO.Dto.Lookup.Output;

namespace Credit.Dashboard.Application.Services.ForbiddenCountries.Queries.GetForbiddenCountries
{
    public class GetForbiddenCountriesQueryHandler : IRequestHandler<GetForbiddenCountriesQuery, List<GetForbiddenCountriesOutputDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly GlobalInfo _globalInfo;
        private readonly IProviderUserManager _userManager;

        public GetForbiddenCountriesQueryHandler(IUnitOfWork unitOfWork, GlobalInfo globalInfo, IProviderUserManager userManager)
        {
            _unitOfWork = unitOfWork;
            _globalInfo = globalInfo;
            _userManager = userManager;
        }

        public async Task<List<GetForbiddenCountriesOutputDto>> Handle(GetForbiddenCountriesQuery request, CancellationToken token)
        {
            var output = new List<GetForbiddenCountriesOutputDto>();

            var loggedInUser = await _userManager.GetProviderUserByUserId(_globalInfo.UserId) ?? throw new AppException(ExceptionEnum.UserNotLoggedIn);
            if (!loggedInUser.ProviderId.HasValue)
                throw new AppException(ExceptionEnum.ProviderIdIsRequired);

            if (_globalInfo.UserTypeId != Constants.ProviderAdminUser)
                throw new AppException(ExceptionEnum.UserMustBeAdmin);

            var currentCoutries = await _unitOfWork.ProviderForbiddenCountry.GetProviderForbiddenCountries(loggedInUser.ProviderId.Value, token);

            output = Mapper.MapperObject.Mapper.Map<List<GetForbiddenCountriesOutputDto>>(currentCoutries);
            return output;
        }
    }
}

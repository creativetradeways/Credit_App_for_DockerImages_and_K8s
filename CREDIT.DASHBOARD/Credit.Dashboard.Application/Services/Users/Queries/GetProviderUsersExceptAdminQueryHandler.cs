using CREDIT.Application.DTO.Dto.Users.Output;
using CREDIT.Auth.Infrastructure.Identity;
using CREDIT.Core.Enum;
using CREDIT.Core.Global;
using DeviceDetectorNET;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Credit.Dashboard.Application.Services.Users.Queries
{
    public class GetProviderUsersExceptAdminQueryHandler : IRequestHandler<GetProviderUsersExceptAdminQuery, List<ProviderUsersOutputDto>>
    {
        private readonly IProviderUserManager _userManager;
        private readonly GlobalInfo _globalInfo;
        public GetProviderUsersExceptAdminQueryHandler(IProviderUserManager userManager, GlobalInfo globalInfo)
        {
            _userManager = userManager;
            _globalInfo = globalInfo;
        }

        public async Task<List<ProviderUsersOutputDto>> Handle(GetProviderUsersExceptAdminQuery request, CancellationToken token)
        {
            var loggedInUser = await _userManager.GetProviderUserByUserId(_globalInfo.UserId) ?? throw new AppException(ExceptionEnum.UserNotLoggedIn);
            if (!loggedInUser.ProviderId.HasValue)
                throw new AppException(ExceptionEnum.ProviderIdIsRequired);

            var users = await _userManager.GetDashboardProviderUsersExceptAdmin(loggedInUser.ProviderId.Value)
                   .AsNoTracking()
                   .Select(x => new ProviderUsersOutputDto
                   {
                       Name = x.UserName,
                       Email = x.Email,
                       PhoneNumber = x.PhoneNumber,
                       UserID = x.Id
                   })
                   .ToListAsync(token);

            if (!users.Any())
              //  throw new AppException(ExceptionEnum.EmptyResponse);
              return new List<ProviderUsersOutputDto>();
            return users;
        }
    }

}


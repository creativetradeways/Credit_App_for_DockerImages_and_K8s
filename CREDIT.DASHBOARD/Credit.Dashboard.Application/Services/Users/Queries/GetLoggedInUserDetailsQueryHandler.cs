using CREDIT.Application.DTO.Dto.Users.Output;
using CREDIT.Auth.Infrastructure.Identity;
using CREDIT.Core.Enum;
using CREDIT.Core.Global;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace Credit.Dashboard.Application.Services.Users.Queries
{
    public class GetLoggedInUserDetailsQueryHandler : IRequestHandler<GetLoggedInUserDetailsQuery, ProviderUsersOutputDto>
    {
        private readonly IProviderUserManager _userManager;
        private readonly GlobalInfo _globalInfo;
        public GetLoggedInUserDetailsQueryHandler(IProviderUserManager userManager, GlobalInfo globalInfo)
        {
            _userManager = userManager;
            _globalInfo = globalInfo;
        }

        public async Task<ProviderUsersOutputDto> Handle(GetLoggedInUserDetailsQuery request, CancellationToken token)
        {
            ProviderUsersOutputDto loggedInUserDetails= new ProviderUsersOutputDto();

            var loggedInUser = await _userManager.GetProviderUserByUserId(_globalInfo.UserId) ?? throw new AppException(ExceptionEnum.UserNotLoggedIn);
            if (!loggedInUser.ProviderId.HasValue)
                throw new AppException(ExceptionEnum.ProviderIdIsRequired);
            loggedInUserDetails.PhoneNumber = loggedInUser.PhoneNumber;
            loggedInUserDetails.Email = loggedInUser.Email;
            loggedInUserDetails.Name = loggedInUser.Name;
            loggedInUserDetails.UserID = loggedInUser.Id;
            loggedInUserDetails.ProductId = loggedInUser.ProductId;
            return loggedInUserDetails;
    
        }
    }

}




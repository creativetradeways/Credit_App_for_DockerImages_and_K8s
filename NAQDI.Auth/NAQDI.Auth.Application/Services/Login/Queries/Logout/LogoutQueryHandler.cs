using Credit.Shared.Helpers;
using Credit.Shared.Services;
using CREDIT.Auth.Core.Entities.Identity;
using CREDIT.Auth.Core.Enum;
using CREDIT.Auth.Core.Global;
using CREDIT.Auth.Core.Helpers;
using CREDIT.Auth.Core.UnitOfWork;
using CREDIT.Auth.Infrastructure.Identity;
using DeviceDetectorNET.Cache;
using MediatR;
using Microsoft.AspNetCore.Http;
using System;
using System.Threading;
using System.Threading.Tasks;
using AuthExceptionEnum = CREDIT.Auth.Core.Enum.AuthExceptionEnum;

namespace CREDIT.Auth.Application.Services.Login.Queries.Logout
{
    public class LogoutQueryHandler : IRequestHandler<LogoutQuery, bool>
    {
        private readonly ProviderUserManager _providerUserManager;
        private readonly CreditAdminUserManager _adminUserManager;
        private readonly ApplicationUserManager _appUserManager;
        private readonly ApplicationSignInManager _signInManager;
        private readonly GlobalInfo _globalInfo; 
        private readonly IUnitOfWork _unitOfWork;
        private readonly IRedisCacheService<GlobalInfo> _cache;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public LogoutQueryHandler(
            ProviderUserManager userManager,
            ApplicationSignInManager signInManager,
            GlobalInfo globalInfo,
            IUnitOfWork unitOfWork,
            IRedisCacheService<GlobalInfo> cache,
            IHttpContextAccessor httpContextAccessor,
            CreditAdminUserManager adminUserManager,
            ApplicationUserManager appUserManager)
        {
            this._providerUserManager = userManager;
            this._signInManager = signInManager;
            this._globalInfo = globalInfo;
            this._unitOfWork = unitOfWork;
            _cache = cache;
            _httpContextAccessor = httpContextAccessor;
            _adminUserManager = adminUserManager;
            _appUserManager = appUserManager;
        }
        public async Task<bool> Handle(LogoutQuery request, CancellationToken token)
        {
            HttpOnlyCookie.DeleteCookie(_httpContextAccessor);
             
            var userId = _globalInfo.UserId;
            ApplicationUser<string> user = null;

            if (_globalInfo.UserTypeId == (int)UserTypeEnum.ProviderAdminUser || _globalInfo.UserTypeId == (int)UserTypeEnum.ProviderUser)            
                user = await _providerUserManager.GetProviderUserByUserId(userId);
            else if (_globalInfo.UserTypeId == (int)UserTypeEnum.CreditAdminUser)
                user = await _adminUserManager.GetAdminUserById(userId);
            else if (_globalInfo.UserTypeId == (int)UserTypeEnum.CreditUser)
                user = await _appUserManager.GetUserByIdAsync(userId);

            if (user == null)
            { //throw new AppException(AuthExceptionEnum.RecordNotExist);
                await _signInManager.SignOutAsync();
                return true;
            }
            _unitOfWork.BeginTran();
            await _signInManager.SignOutAsync();
            await DeleteUserSessions(user, token);

            _unitOfWork.CommitTran();
            return true;
        }
        private async Task DeleteUserSessions(ApplicationUser<string> user, CancellationToken token)
        {

            _cache.DeleteSessionKeysByPrefix(UserSession.GetUserSessionByUserName(user.UserName));

            //var userSessions = await _unitOfWork.UserSession.GetActiveSessions(token, x => x.UserId == user.Id);//to be removed if decision confirmed.
            //if (userSessions?.Count > 0)
            //{
            //    foreach (var session in userSessions)
            //    {
            //        await _unitOfWork.UserSession.DeleteAsync(session);
            //        //_cache.DeleteAsync("Session" + session.SessionId).Wait();
            //        //_cache.DeleteAsync("u:" + user.UserName + "s:" +session.SessionId).Wait();
            //        _cache.DeleteAsync(UserSession.GetUserSession(user.UserName, session.SessionId)).Wait();

            //    }
            //    await _unitOfWork.CompleteAsync(token);
            //}
        
        }
    }
}

using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Credit.Shared.Helpers;
using CREDIT.Auth.Core;
using CREDIT.Auth.Core.Dto.Authentication.OutPut;
using CREDIT.Auth.Core.Enum;
using CREDIT.Auth.Core.Global;
using CREDIT.Auth.Core.Helpers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using System.Linq;

namespace CREDIT.Auth.Infrastructure.Identity
{
    public class TokenHondler : ITokenHondler
    {
        private readonly IRedisCacheService<GlobalInfo> _cache;
        private readonly AuthAppSettingsConfiguration _settings;
        private readonly ApplicationUserManager _applicationUserManager;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IAuthUtilities _utilities;
        private readonly RoleManager<ApplicationRole<string>> _roleManager;

        public TokenHondler(
            IRedisCacheService<GlobalInfo> cache,
            AuthAppSettingsConfiguration settings,
            ApplicationUserManager applicationUserManager,
            IHttpContextAccessor httpContextAccessor,
            IAuthUtilities utilities,
            RoleManager<ApplicationRole<string>> roleManager)
        {
            this._cache = cache;
            this._settings = settings;
            this._applicationUserManager = applicationUserManager;
            _httpContextAccessor = httpContextAccessor;
            _utilities = utilities;
            _roleManager = roleManager;
        }
        public async Task<IdentityOutputBase<T>> GetToken<T>(string userId, string deviceId) where T : EndLoginOutput, new()
        {
            var output = new IdentityOutputBase<T>
            {
                Result = new T()
            };

            var user = await _applicationUserManager.FindByIdAsync(userId);

            if (user == null)
                throw new AppException(AuthExceptionEnum.RecordNotExist);


            IList<string> roles = new List<string>();
            if (user.UserTypeId == (int)UserTypeEnum.CreditAdminUser || user.UserTypeId == (int)UserTypeEnum.FinanceUserDashboard)
            {
                roles = await _applicationUserManager.GetRolesAsync(user);
                if (roles.Count == 0 || roles == null)
                    throw new AppException(AuthExceptionEnum.RoleNotExist);
            }

            string providerName = string.Empty;
            if (user.ProviderId != null && user.ProviderId > 0)
            {

            }

            string SessionId = _utilities.GetNewReferenceId();

            var claims = new List<Claim>
            {
                new Claim("SessionId", SessionId ?? string.Empty),
                new Claim("Email", user.Email ?? string.Empty),
                new Claim("UserName", user.UserName ?? string.Empty),
                new Claim("IsActive", user.EmailConfirmed.ToString()),
                new Claim("DeviceId", deviceId ?? string.Empty),
                new Claim("MobileNumber", user.PhoneNumber ?? string.Empty),
                new Claim("ClientId", user.ClientId ?? string.Empty),
                new Claim("ProviderId", (user.ProviderId ?? 0).ToString()),
                new Claim("ClientDateOfBirth", user.ClientDateOfBirth ?? string.Empty),
                new Claim("UserTypeId", user.UserTypeId.ToString())
            };

            //foreach (var role in roles)
            //{
            //    //claims.Add(new Claim(ClaimTypes.Role, role));

            //    // Optional: load role-based permissions from AspNetRoleClaims
            //    //var roleEntity = await _roleManager.FindByNameAsync(role);

            //    //if (roleEntity != null)
            //    //{
            //    //    var roleClaims = await _roleManager.GetClaimsAsync(roleEntity);
            //    //    foreach (var rc in roleClaims)
            //    //    {
            //    //        // Avoid duplicates
            //    //        if (!claims.Any(c => c.Type == rc.Type && c.Value == rc.Value))
            //    //            claims.Add(rc);  // e.g., Claim(Type="Permission", Value="ViewDashboard")
            //    //    }
            //    //}

            //    claims.Add(new Claim(ClaimTypes.Role, role));

            //    var roleEntity = await _roleManager.FindByNameAsync(role);
            //    if (roleEntity != null)
            //    {

            //        claims.Add(new Claim("RoleIds", roleEntity.Id));

            //        var roleClaims = await _roleManager.GetClaimsAsync(roleEntity);
            //        foreach (var rc in roleClaims)
            //        {
            //            if (!claims.Any(c => c.Type == rc.Type && c.Value == rc.Value))
            //                claims.Add(rc);
            //        }
            //    }
            //}

            foreach (var role in roles)
            {
                var roleEntity = await _roleManager.FindByNameAsync(role);

                if (roleEntity != null)
                {

                    if (!claims.Any(c => c.Type == "RoleNames" && c.Value == roleEntity.Name))
                    {
                        claims.Add(new Claim("RoleNames", roleEntity.Name));
                    }


                    if (!claims.Any(c => c.Type == "RoleIds" && c.Value == roleEntity.Id))
                    {
                        claims.Add(new Claim("RoleIds", roleEntity.Id));
                    }


                    var roleClaims = await _roleManager.GetClaimsAsync(roleEntity);

                    foreach (var rc in roleClaims)
                    {
                        if (!claims.Any(c => c.Type == rc.Type && c.Value == rc.Value))
                        {
                            claims.Add(rc);
                        }
                    }
                }
            }

            var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.JWT.SecretKey));
            var encryptionKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.JWT.EncryptionKey));

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                //Subject = new ClaimsIdentity(claims),
                //Expires = DateTime.UtcNow.AddMinutes(_settings.Settings.TokenExpiryMinutes),
                //SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.JWT.SecretKey)), SecurityAlgorithms.HmacSha256Signature)

                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddMinutes(_settings.Settings.TokenExpiryMinutes),
                SigningCredentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256),
                EncryptingCredentials = new EncryptingCredentials(encryptionKey, SecurityAlgorithms.Aes256KW, SecurityAlgorithms.Aes256CbcHmacSha512
    )
            };


            var tokenHandler = new JwtSecurityTokenHandler();
            var securityToken = tokenHandler.CreateToken(tokenDescriptor);
            var token = tokenHandler.WriteToken(securityToken);

            output.ErrorCode = IdentityOutputBase<T>.ErrorCodes.Success;
            output.Result = new T();
            //output.Result.Token = token;
            //output.Result.Expires = settings.ExpirySettings.TokenExpiryMinutes;
            output.Result.Email = user.Email;
            output.Result.MobileNumber = user.PhoneNumber;
            //output.Result.UserId = user.Id;
            output.Result.PhoneNumberConfirmed = user.PhoneNumberConfirmed;
            output.Result.ExpiryDate = DateTime.Now.AddMinutes(_settings.Settings.TokenExpiryMinutes);
            //output.Result.UserName = user.Email.Split("@")[0];
            output.Result.ClientDateOfBirth = user.ClientDateOfBirth;
            output.Result.ClientId = user.ClientId;
            output.Result.IsActive = user.EmailConfirmed;
            output.Result.Name = user.Name?.ToString();
            output.Result.UserTypeId = user.UserTypeId;
            //output.Result.ProviderName =  //todo://

            SetSessionInCash(SessionId, deviceId, user);

            if (_settings.Settings.IsRunningOnLocalhost)
            {
                _httpContextAccessor.HttpContext.Response.Cookies.Append("jwt", token, new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.None
                });
            }
            else
            {
                _httpContextAccessor.HttpContext.Response.Cookies.Append("jwt", token, new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.None,
                    Path = "/",
                    Domain = ".credit.sa"
                });
            }


            return output;
        }  

        private void SetSessionInCash(string SessionId, string deviceId, Core.Entities.Identity.ApplicationUser<string> user)
        {
            var activeUser = new GlobalInfo
            {
                EmailAddress = user.Email,
                UserId = user.Id,
                SessionID = SessionId,
                UserName = user.UserName,
                PhoneNumber = user.PhoneNumber,
                ClientId = user.ClientId,
                ClientDateOfBirth = user.ClientDateOfBirth,
                DeviceId = deviceId,
                UserTypeId = user.UserTypeId
            };
            var isdeleteSessionForUSer = _cache.DeleteSessionKeysByPrefix("u:" + user.UserName);

            //  _cache.SetAsync("Session" + activeUser.SessionID.ToString(), activeUser, TimeSpan.FromMinutes(_settings.Settings.TokenExpiryMinutes)).Wait();
            //_cache.SetAsync("Session" + user.UserName+ activeUser.SessionID.ToString(), activeUser, TimeSpan.FromMinutes(_settings.Settings.TokenExpiryMinutes)).Wait();
            //_cache.SetAsync("u:" + user.UserName+"s:"+ activeUser.SessionID.ToString(), activeUser, TimeSpan.FromMinutes(_settings.Settings.TokenExpiryMinutes)).Wait();
            _cache.SetAsync(UserSession.GetUserSession(user.UserName, activeUser.SessionID.ToString()), activeUser, TimeSpan.FromMinutes(_settings.Settings.TokenExpiryMinutes)).Wait();
        }
    }
}

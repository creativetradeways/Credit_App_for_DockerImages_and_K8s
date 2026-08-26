//using Microsoft.AspNetCore.Hosting;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.Extensions.Hosting;
//using Microsoft.IdentityModel.Tokens;
//using NQDI.Dashboard.Application.Dto.Auth;
//using NQDI.Dashboard.Application.Services.Interfaces;
//using NQDI.Dashboard.Core;
//using NQDI.Dashboard.Core.Global;
//using NQDI.Dashboard.Core.Global.Enum;
//using NQDI.Dashboard.Infrastructure.Identity;
//using System;
//using System.Collections.Generic;
//using System.IdentityModel.Tokens.Jwt;
//using System.Security.Claims;
//using System.Text;
//using System.Threading.Tasks;
//namespace NQDI.Dashboard.Application.Services
//{
//	public class AuthenticateService : IAuthenticateService
//	{
//		private readonly ApplicationUserManager userManager;
//		private readonly GlobalInfo globalInfo;
//		private readonly AppSettingsConfiguration settings;
//		private readonly IWebHostEnvironment env;
//		public AuthenticateService(
//			ApplicationUserManager userManager,
//			GlobalInfo globalInfo,
//			AppSettingsConfiguration settings,
//			IWebHostEnvironment env)
//		{
//			this.userManager = userManager;
//			this.globalInfo = globalInfo;
//			this.settings = settings;
//			this.env = env;
//		}
//		public async Task<object> Login(LoginDto model)
//		{
//			var user = await userManager.Users
//				 .FirstOrDefaultAsync(x => x.UserName == model.UserName && x.IsStopped == false);
//			if (user != null && await userManager.CheckPasswordAsync(user, model.Password))
//			{
//				globalInfo.UserId = user.Id.ToString();
//				globalInfo.UserName = user.UserName;
//				var userRoles = await userManager.GetRolesAsync(user);
//				var authClaims = new List<Claim>
//				{
//					new Claim(ClaimTypes.Name, user.UserName),
//					new Claim("userId",user.Id.ToString()),
//					new Claim(ClaimTypes.NameIdentifier, user.Id),
//					new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
//				};
//				foreach (var userRole in userRoles)
//				{
//					authClaims.Add(new Claim(ClaimTypes.Role, userRole));
//				}
//				var authSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings.JWT.SecretKey));
//				DateTime expires = DateTime.Now.AddHours(24);
//				if (env.IsDevelopment())
//				{
//					expires = DateTime.Now.AddMonths(1);
//				}
//				var token = new JwtSecurityToken(
//					issuer: settings.JWT.Issuer,
//					audience: settings.JWT.Audience,
//					expires: expires,
//					claims: authClaims,
//					signingCredentials: new SigningCredentials(authSigningKey, SecurityAlgorithms.HmacSha256)
//					);
//				return new TokenDto
//				{
//					Token = new JwtSecurityTokenHandler().WriteToken(token),
//					Expiration = token.ValidTo
//				};
//			}
//			throw new AppException(ExceptionEnum.WrongCredentials);
//		}
//	}
//	public class TokenDto
//	{
//		public string Token { get; set; }
//		public DateTime Expiration { get; set; }
//	}
//}

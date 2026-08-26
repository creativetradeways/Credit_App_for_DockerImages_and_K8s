using CREDIT.Auth.Core.Dto.Authentication.OutPut;
using CREDIT.Auth.Core.Entities.Identity;
using CREDIT.Auth.Infrastructure.Identity;
using CREDIT.Integration.Core.Dto.Integeration.MobileVerification.InPut;
using CREDIT.Integration.Core.Enum;
using MediatR;
using Microsoft.AspNetCore.Identity;
using System.Threading.Tasks;
using System.Threading;
using System;
using AuthExceptionEnum = CREDIT.Auth.Core.Enum.AuthExceptionEnum;
using CREDIT.Auth.Core.Global;
using System.Linq;
using CREDIT.Core.Entities.Users;
using CREDIT.Core.Enum;
using Newtonsoft.Json;
using Org.BouncyCastle.Asn1.Ocsp;
using System.Web;
using CREDIT.Auth.Infrastructure.Helpers;
using CREDIT.Auth.Core.Helpers;
using CREDIT.Auth.Core;
using Credit.Shared.Helpers;
using Credit.Shared.Enum;

namespace CREDIT.Auth.Application.Admin.AdminServices.Authenticate.Commands.BeginAdminRegister
{
	public class BeginAdminRegisterCommandHandler : IRequestHandler<BeginAdminRegisterCommand, BeginAdminRegisterOutput>
	{
		private readonly ICreditAdminUserManager _userManager;
		private readonly ApplicationUserManager _appUserManager;
		private readonly IAuthEmailNotification _mailSender;
		private readonly IUserPasswordService _userPasswordService;
        private readonly AuthAppSettingsConfiguration _settings;

        public BeginAdminRegisterCommandHandler(
            ICreditAdminUserManager userManager,
            IAuthEmailNotification mailSender,
            IUserPasswordService userPasswordService,
            ApplicationUserManager appUserManager,
            AuthAppSettingsConfiguration settings)
        {
            this._userManager = userManager;
            _mailSender = mailSender;
            _userPasswordService = userPasswordService;
            _appUserManager = appUserManager;
            _settings = settings;
        }
        public async Task<BeginAdminRegisterOutput> Handle(BeginAdminRegisterCommand request, CancellationToken token)
		{
			var repeatedUser = await _userManager.GetAdminUserByEmail(
				request.request.CompanyEmail);

			if (repeatedUser != null && repeatedUser.PhoneNumber == request.request.PhoneNumber)
				throw new AppException(AuthExceptionEnum.PhoneNumberAlreadyExist);

			if (repeatedUser != null && repeatedUser.Email.ToLower() == request.request.CompanyEmail.ToLower())
				throw new AppException(AuthExceptionEnum.EmailAlreadyExist);

			var input = MobileVerificationInPutDTO.Create(id: "id", mobile: request.request.PhoneNumber);

			//generate pass
			var randomPassword = _userPasswordService.GeneratePassword();

			var user = new ApplicationUser<string>();
			user.Name = request.request.Name;
			user.UserName = request.request.CompanyEmail;
			user.Email = request.request.CompanyEmail;
			user.PhoneNumber = request.request.PhoneNumber;
            user.ProviderId = request.request.ProviderId;

            user.PhoneNumberConfirmed = true;
			user.EmailConfirmed = true;
			//user.LastSuccessLogin = DateTime.UtcNow;
			user.CreateDate = DateTime.Now;
			user.UserTypeId = Constants.ProviderAdminUser;
            user.ProviderUserIsActivated = false;

			//Product Types Addition//

			user.ProductId = request.request.ProductId;


			CreateUser(randomPassword, user);
			await _userPasswordService.AddUserPassword(randomPassword, user.Id, token);

			await SendEmail(request, randomPassword, user, token);
			//await SendActivationEmail(request, user, token);

			return new BeginAdminRegisterOutput { Success = true };
		}

		private async Task<string> SendActivationEmail(BeginAdminRegisterCommand request, ApplicationUser<string> user, CancellationToken token)
		{
			var key = AESEncryption.Encrypt(JsonConvert.SerializeObject(
						new
						{
							UserId = user.Id,
							CreatedDate = DateTime.Now,
							Phone = request.request.PhoneNumber,
							UserEmail = request.request.CompanyEmail,
						}
					), _settings.Settings.SecurityManager);
			key = HttpUtility.UrlEncode(key);
			var input = CREDIT.Auth.Core.Dto.Email.Input.AuthSendEmailInputDto.Create
				  (
				  Lang: GlobalInfo.lang,
				 UserId: user.Id,
				 QuotationNo: "",
				 CreateionDate: "",
				 Status: "",
				 Type: ProductTypeEnum.PersonalLoan.ToString(),
				 Provider: "",
				 Method: EN_MailMethodsEnum.ActivationEmail,
				 To: user.Email,
				 ClientId: user.ClientId,
				 ProductTypeId: 0,
				  Token: key //,
				// Message: ""
				);

			var res = await _mailSender.SendMailAsync(input, token);
			if (!res.IsSuccessStatusCode)
				throw new AppException(AuthExceptionEnum.SendMailFailed);
			return key;
		}

		private void CreateUser(string randomPassword, ApplicationUser<string> user)
		{
			var addRes = _appUserManager.CreateAsync(user, randomPassword).Result;
			if (!addRes.Succeeded)
			{
				ValidatePassword(addRes);

				if (addRes.Errors.First().Code == "DuplicateUserName")
					throw new AppException(AuthExceptionEnum.UserAlreadyExists);

				throw new AppException(AuthExceptionEnum.CreateUserFailed);
			}
		}
		private static void ValidatePassword(IdentityResult addRes)
		{
			if (addRes.Errors.ToList()[0].Code == "PasswordTooShort")
				throw new AppException(AuthExceptionEnum.PasswordFormatNotValid);

			if (addRes.Errors.ToList()[0].Code == "PasswordRequiresUpper")
				throw new AppException(AuthExceptionEnum.PasswordRequiresUpper);

			if (addRes.Errors.ToList()[0].Code == "PasswordRequiresNonAlphanumeric")
				throw new AppException(AuthExceptionEnum.PasswordRequiresNonAlphanumeric);

			if (addRes.Errors.ToList()[0].Code == "PasswordRequiresDigit")
				throw new AppException(AuthExceptionEnum.PasswordRequiresDigit);
		}
		private async Task SendEmail(BeginAdminRegisterCommand request, string randomPassword, ApplicationUser<string> user, CancellationToken token)
		{
			var model = CREDIT.Auth.Core.Dto.Email.Input.AuthSendEmailInputDto.Create
							(
							Lang: GlobalInfo.lang,
							UserId: user.Id,
							QuotationNo: "",
							CreateionDate: DateTime.Now.ToString(),
							Status: "",
							Type: "",
							Provider: "",
							Method: EN_MailMethodsEnum.EmailMessage,
							To: request.request.CompanyEmail,
							ClientId: "",
							ProductTypeId: 0,
							Token: "" ,
							RandomPassword: randomPassword+"|"+ _settings.IdentityUrl.ActivateDashboardUser
                            //   Message: $"your password is {randomPassword} \r\n" +
                            //          $"activation link is {_settings.IdentityUrl.ActivateDashboardUser}"                            
                            );

			var res = await _mailSender.SendMailAsync(model, token);
			if (!res.IsSuccessStatusCode)
				throw new AppException(AuthExceptionEnum.SendMailFailed);
		}
	}
}
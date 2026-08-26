using Credit.Shared.Models;
using CREDIT.Auth.Application.Services.Devices.Services;
using CREDIT.Auth.Core;
using CREDIT.Auth.Core.Dto.Authentication.OutPut;
using CREDIT.Auth.Core.Entities.Identity;
using CREDIT.Auth.Core.Entities.User;
using CREDIT.Auth.Core.Enum;
using CREDIT.Auth.Core.Global;
using CREDIT.Auth.Core.Helpers;
using CREDIT.Auth.Core.Repositories.User;
using CREDIT.Auth.Core.UnitOfWork;
using CREDIT.Auth.Infrastructure.Identity;
using CREDIT.Core.Enum;
using CREDIT.Integration.Application.Services.Interfaces;
using CREDIT.Integration.Application.Services.Nafath.Queries.RetriveRequestStatus;
using CREDIT.Integration.Core.Enum;
using MediatR;
using Newtonsoft.Json;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using UAParser;
using AuthExceptionEnum = CREDIT.Auth.Core.Enum.AuthExceptionEnum;

namespace CREDIT.Auth.Application.Services.Register.Commands.EndRegisteration
{
	public class EndRegisterationCommandHandler : IRequestHandler<EndRegisterationCommand, EndRegisterOutput>
	{

		private readonly ApplicationUserManager _userManager;
		private readonly IUnitOfWork _unitOfWork;
		private readonly IAuthEmailNotification _mailSender;
		private readonly IAuthSmsNotification _smsProvider;
		private readonly IAuthOtpService _otpService;
		private readonly IUserPasswordService _userPasswordService;
		private readonly IMediator _mediator;
		private readonly AuthAppSettingsConfiguration _settings;
		private readonly IYakeenService _YakeenService;
		private readonly ITokenHondler _tokenHondlerHandler;
		private readonly ISessionManager _sessionManager;
        private readonly IDeviceService _deviceService;
        private readonly IAuthUtilities _utilities;

        public EndRegisterationCommandHandler(
              ApplicationUserManager userManager
            , IUnitOfWork unitOfWork
            , IUserOTPRepository otpRepository
            , IAuthEmailNotification mailSender
            , IAuthSmsNotification smsProvider
            , IAuthOtpService oTpService
            , IUserPasswordService userPasswordService
            , IMediator mediator
            , AuthAppSettingsConfiguration settings
            , IYakeenService yakeenService
            , ITokenHondler tokenHondlerHandler
            , ISessionManager sessionManager
            , IDeviceService deviceService,
IAuthUtilities utilities)
        {
            _userManager = userManager;
            _unitOfWork = unitOfWork;
            _mailSender = mailSender;
            _smsProvider = smsProvider;
            _otpService = oTpService;
            _userPasswordService = userPasswordService;
            _mediator = mediator;
            _settings = settings;
            _YakeenService = yakeenService;
            _tokenHondlerHandler = tokenHondlerHandler;
            _sessionManager = sessionManager;
            _deviceService = deviceService;
            _utilities = utilities;
        }
        public async Task<EndRegisterOutput> Handle(EndRegisterationCommand request, CancellationToken token)
		{
			if (!request.request.Disclaimer)
				throw new AppException(AuthExceptionEnum.DisclaimerError);

			await _otpService.VerifyCreditUserOtpOnVerifyRegistration(SMSMethodEnum.RegisterOTP, request.request.PhoneNumber, request.request.Otp, request.request.ClientId, token);

			//if (!_settings.NafathSettings.Development)
			//{
			//	await _mediator.Send(
			//		new GetRequestStatusFromDBQuery(
			//			new Integration.Core.Dto.Nafath.Input.NafathRequestInput { TransId = request.request.TransId }), token);
			//}

			var user = Mapper.MapperObject.Mapper.Map<ApplicationUser<string>>(request.request);
            var yakeenClient = await _YakeenService.GetYakeenClient(user.ClientId, token);

            user.PhoneNumberConfirmed = false;
			user.EmailConfirmed = false;
			user.LastSuccessLogin = DateTime.UtcNow;
			user.PhoneNumberConfirmed = true;
			user.CreateDate = DateTime.Now;
			user.UserTypeId = (int)UserTypeEnum.CreditUser;
            user.Name = yakeenClient.FirstNameT + " " + yakeenClient.FatherNameT + " " + yakeenClient.FamilyNameT + " " + yakeenClient.GrandFatherNameT ;

            var existingUser = await _userManager.FindByEmailAsync(user.Email);
			if (existingUser != null)
			{
                throw new AppException(AuthExceptionEnum.UserAlreadyExists);
                //if (!existingUser.IsDeleted)
                //	throw new AppException(AuthExceptionEnum.UserAlreadyExists);

                // Re-activate deleted user
                //await ReactivateDeletedUser(existingUser, user, request.request.Password, token);
                //user = existingUser;				
			}
			else
			{
				var createUser = await _userManager.CreateAsync(user, request.request.Password);
				if (!createUser.Succeeded)
					HandlePasswordErrors(createUser.Errors.FirstOrDefault()?.Code);
				
				await _userPasswordService.AddUserPassword(request.request.Password, user.Id, token);
			}

			//UserSession newSession = await _sessionManager.AddUserSessionAsync(user, token);
			//if (newSession.Id <= 0)
			//	throw new AppException(AuthExceptionEnum.FailedGenerateUserSession);

			await _unitOfWork.CompleteAsync(token);

            string userAgent = _utilities.GetUserAgent();

            DeviceDto deviceDto = new DeviceDto
            {
                Channel = request.request.Channel,
                DeviceId = request.request.DeviceId,
                DeviceModel = request.request.DeviceModel,
                DeviceType = request.request.DeviceType,
                Firebasetoken = request.request.Firebasetoken,
                Version = request.request.Version,
                ProductType = request.request.ProductType
            };
            await _deviceService.ManageUserDevices(deviceDto, user, userAgent, token);

            string key = await SendActivationEmail(request, user, token);

			var tokenResult = await _tokenHondlerHandler.GetToken<EndRegisterOutput>(user.Id, request.request.DeviceId);

			if (yakeenClient != null)
				tokenResult.Result.UserName = !string.IsNullOrEmpty(yakeenClient?.FirstNameT) ? yakeenClient.FirstNameT : yakeenClient.FirstNameAr;

			tokenResult.Result.Success = true;
			tokenResult.Result.Key = key;

			return tokenResult.Result;
		}

		private async Task ReactivateDeletedUser(ApplicationUser<string> existingUser, ApplicationUser<string> newUserData, string newPassword, CancellationToken token)
		{
			existingUser.IsDeleted = false;

			// Update user fields from new registration data (customize fields as needed)
			existingUser.PhoneNumber = newUserData.PhoneNumber;
			existingUser.PhoneNumberConfirmed = true;
			existingUser.EmailConfirmed = false;
			existingUser.LastSuccessLogin = DateTime.UtcNow;
			existingUser.CreateDate = DateTime.UtcNow;
			existingUser.UserTypeId = newUserData.UserTypeId;

			var updateResult = await _userManager.UpdateAsync(existingUser);
			if (!updateResult.Succeeded)
				throw new AppException(AuthExceptionEnum.RecordUpdateFailed);

			// Reset password
			var resetToken = await _userManager.GeneratePasswordResetTokenAsync(existingUser);
			var passwordChangeResult = await _userManager.ResetPasswordAsync(existingUser, resetToken, newPassword);
			if (!passwordChangeResult.Succeeded)
				HandlePasswordErrors(passwordChangeResult.Errors.FirstOrDefault()?.Code);

			await _userPasswordService.AddUserPassword(newPassword, existingUser.Id, token);
		}
		private void HandlePasswordErrors(string pwdError)
		{
			throw pwdError switch
			{
				"PasswordTooShort" => new AppException(AuthExceptionEnum.PasswordFormatNotValid),
				"PasswordRequiresUpper" => new AppException(AuthExceptionEnum.PasswordRequiresUpper),
				"PasswordRequiresNonAlphanumeric" => new AppException(AuthExceptionEnum.PasswordRequiresNonAlphanumeric),
				"PasswordRequiresDigit" => new AppException(AuthExceptionEnum.PasswordRequiresDigit),
				_ => new AppException(AuthExceptionEnum.RecordUpdateFailed),
			};
		}

		private async Task<string> SendActivationEmail(EndRegisterationCommand request, ApplicationUser<string> user, CancellationToken token)
		{
			var key = JsonConvert.SerializeObject(
						new KeyModel
						{
							//UserId = user.Id,
							CreatedDate = DateTime.Now,
							ClientId = request.request.ClientId,
							UserEmail = request.request.Email,
						}
					);
			key = HttpUtility.UrlEncode(key);
			var input = Core.Dto.Email.Input.AuthSendEmailInputDto.Create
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
				 ProductTypeId: request.request.ProductType,
				 Token: string.Empty//,
				// Message: ""
				);

			var res = await _mailSender.SendMailAsync(input, token);
			if (!res.IsSuccessStatusCode)
				throw new AppException(AuthExceptionEnum.SendMailFailed);
			return key;
		}
	}
}

using CREDIT.Auth.Application.Services.UseCases;
using CREDIT.Auth.Core;
using CREDIT.Auth.Core.Dto.Authentication.OutPut;
using CREDIT.Auth.Core.Entities.User;
using CREDIT.Auth.Core.Global;
using CREDIT.Auth.Core.Helpers;
using CREDIT.Auth.Core.UnitOfWork;
using CREDIT.Auth.Infrastructure.Helpers;
using CREDIT.Auth.Infrastructure.Identity;
using CREDIT.Core.Enum;
using CREDIT.Auth.Core.Dto.SMS;
using CREDIT.Integration.Core.Enum;
using MediatR;
using AuthExceptionEnum = CREDIT.Auth.Core.Enum.AuthExceptionEnum;

namespace CREDIT.Auth.Application.Dashboard.Services.UserServices.Commands.BeginActivate
{
	public class EndActivateDashoardUserCommandHandler : IRequestHandler<BeginActivateCommand, BeginActivateDashboardAccountOutput>
	{
		private readonly ProviderUserManager _userManager;
		private readonly ApplicationUserManager _appUserManager;
		private readonly IAuthEmailNotification _mailSender;
		private readonly IUserPasswordService _userPasswordService;
		private readonly ApplicationSignInManager _signInManager;
		private readonly IUnitOfWork _unitOfWork;
		private readonly IAuthUtilities _utilities;
        private readonly IAuthSmsNotification _smsProvider;
        private readonly AuthAppSettingsConfiguration _settings;

        public EndActivateDashoardUserCommandHandler(
            ProviderUserManager userManager,
            IAuthEmailNotification mailSender,
            IUserPasswordService userPasswordService,
            ApplicationUserManager appUserManager,
            ApplicationSignInManager signInManager,
            IUnitOfWork unitOfWork,
            IAuthUtilities utilities,
            IAuthSmsNotification smsProvider,
            AuthAppSettingsConfiguration settings)
        {
            this._userManager = userManager;
            _mailSender = mailSender;
            _userPasswordService = userPasswordService;
            _appUserManager = appUserManager;
            _signInManager = signInManager;
            _unitOfWork = unitOfWork;
            _utilities = utilities;
            _smsProvider = smsProvider;
            _settings = settings;
        }
        public async Task<BeginActivateDashboardAccountOutput> Handle(BeginActivateCommand request, CancellationToken token)
		{
			var output = new BeginActivateDashboardAccountOutput();
			var existingUser = await _userManager.GetProviderUserByEmail(request.request.Email);

			if (existingUser == null)
				throw new AppException(AuthExceptionEnum.UserNotFound);

			if (existingUser.ProviderUserIsActivated != null && existingUser.ProviderUserIsActivated.Value)
				throw new AppException(AuthExceptionEnum.UserAlreadyActivated);

			//         if (!existingUser.EmailConfirmed)
			//{
			//	var input = CREDIT.Auth.Core.Dto.Email.Input.SendEmailInputDto.Create
			//	(
			//	  Lang: "En",
			//	 UserId: existingUser.Id,
			//	 QuotationNo: "",
			//	 CreateionDate: "",
			//	 Status: "",
			//	 Type: "",
			//	 Provider: "",
			//	 Method: EN_MailMethodsEnum.ReactivationEmail,
			//	 To: existingUser.Email,
			//	 ClientId: "",
			//	 ProductTypeId: 0,
			//	 Token: "",
			//	 Message: ""
			//	);
			//	var res = await _mailSender.SendMailAsync(input, token);
			//	if (!res)
			//		throw new AppException(ExceptionEnum.SendMailFailed);
			//}
			//else
			//{
			//	throw new AppException(ExceptionEnum.EmailAlreadyConfirmed);
			//}

			//var userOtp = await _unitOfWork.UserOTP.GetUserOTPByNin(user.ClientId.Trim(), token);
			//if (user.LastSuccessLogin == null || user.LastSuccessLogin.Value.AddMonths(_settings.ExpirySettings.RecactivateEmailPeriod) < DateTime.Now)// if user not active for 3 months
			//{
			//	var input = CREDIT.Auth.Core.Dto.Email.Input.SendEmailInputDto.Create
			//			  (
			//	  Lang: GlobalInfo.lang,
			//	 UserId: user.Id,
			//	 QuotationNo: "",
			//	 CreateionDate: "",
			//	 Status: "",
			//	 Type: ProductTypeEnum.PersonalLoan.ToString(),
			//	 Provider: "",
			//	 Method: EN_MailMethodsEnum.DecactivateEmail,
			//	 To: user.Email,
			//	 ClientId: user.ClientId,
			//	 ProductTypeId: request.request.ProductType,
			//	 Token: "",
			//	 Message: ""
			//	);
			//	var res = await _mailSender.SendMailAsync(input, token);
			//	if (!res)
			//		throw new AppException(ExceptionEnum.SendMailFailed);

			//	throw new AppException(ExceptionEnum.UserNotActiveFor3Months);
			//}

			//if (existingUser.LockoutEnd != null)
			//{
			//	var input = CREDIT.Auth.Core.Dto.Email.Input.SendEmailInputDto.Create
			//	  (
			//	  Lang: GlobalInfo.lang,
			//	 UserId: existingUser.Id,
			//	 QuotationNo: "",
			//	 CreateionDate: "",
			//	 Status: "",
			//	 Type: "",
			//	 Provider: "",
			//	 Method: EN_MailMethodsEnum.AccountLockedOut,
			//	 To: existingUser.Email,
			//	 ClientId: "",
			//	 ProductTypeId: 0,
			//	 Token: "",
			//	 Message: ""
			//	);
			//	var res = await _mailSender.SendMailAsync(input, token);
			//	if (!res)
			//		throw new AppException(ExceptionEnum.SendMailFailed);

			//	throw new AppException(ExceptionEnum.UserIsLocked);
			//}

			//var result0 = await _signInManager.CheckPasswordSignInAsync(existingUser, request.request.TempPassword, false);
			var result = await _signInManager.PasswordSignInAsync(existingUser.Email, request.request.TempPassword, false, true);
            //string ss = AESEncryption.Encrypt(request.request.TempPassword);
            if (!result.Succeeded)
				throw new AppException(AuthExceptionEnum.UserLoginDataNotCorrect);

			//var allActiveSessions = await _unitOfWork.UserSession.GetActiveSessions(token, x => x.UserId == user.Id);
			//var currentActiveSession = allActiveSessions.FirstOrDefault();

			//string userAgent = _utilities.GetUserAgent();
			//_deviceName = _utilities.GetDeviceName(userAgent);

			//await ManageUserDevices(request.request, user, userAgent, token);

			string otp = _utilities.GetOtpRandom().ToString();
			var sendSmsRes = await SendOtpSms(
				existingUser.Email, 
				existingUser.PhoneNumber, 
				otp, 
				SMSMethodEnum.LoginOTP,
                existingUser.UserTypeId,
                token);
			if (!sendSmsRes)
			{
				throw new AppException(AuthExceptionEnum.SendSMSFailed);
			}
			if (_settings.Environment.ToLower() == "testing")
			{
				output.OTP = otp;
			}
			output.Success = true;
			return output;


			//if (result.IsLockedOut)
			//{
			//	var input = CREDIT.Auth.Core.Dto.Email.Input.SendEmailInputDto.Create(
			//	  Lang: GlobalInfo.lang,
			//	 UserId: user.Id,
			//	 QuotationNo: "",
			//	 CreateionDate: "",
			//	 Status: "",
			//	 Type: ProductTypeEnum.PersonalLoan.ToString(),
			//	 Provider: "",
			//	 Method: EN_MailMethodsEnum.AccountLockedOut,
			//	 To: user.Email,
			//	 ClientId: user.ClientId,
			//	 ProductTypeId: request.request.ProductType,
			//	 Token: "",
			//	 Message: ""
			//	);
			//	var res = await _mailSender.SendMailAsync(input, token);
			//	if (!res)
			//		throw new AppException(ExceptionEnum.SendMailFailed);

			//	throw new AppException(ExceptionEnum.UserIsLocked);
			//}
		}

        private async Task<bool> SendOtpSms(
			string email, 
			string mobile, 
			string otp, 
			SMSMethodEnum method,
            int UserTypeId,
            CancellationToken token)
        {
            try
            {
                UserOTP newOtp = UserOTP.CreateDashboardUserOTP(
					method.ToString(), 
					mobile, 
					email, 
					otp,
                    UserTypeId,
                    _settings.Settings.OtpExpiryDateMinutes);

                var smsModel = new AuthSMSRequestDTO
                {
                    PhoneNumber = mobile,
                    Method = method.ToString(),
                    Otp = otp,
                    Email = email,
                    SmsTemplate = "SMSLogin"
                };
                var smsOutput = await _smsProvider.SendSmsAsync(smsModel, token);
                if (smsOutput.IsSuccessStatusCode)
                {
                    await _unitOfWork.UserOTP.AddAsync(newOtp, token);
                    await _unitOfWork.CompleteAsync(token);
                    return true;
                }
                return false;
            }
            catch (Exception e)
            {
                throw new AppException(AuthExceptionEnum.SendSMSFailed);
            }
        }
    }
}

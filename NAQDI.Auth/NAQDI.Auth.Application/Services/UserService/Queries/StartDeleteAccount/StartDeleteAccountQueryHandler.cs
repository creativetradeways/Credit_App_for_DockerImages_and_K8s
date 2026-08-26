using MediatR;
using Microsoft.AspNetCore.Identity;
using CREDIT.Auth.Application.Services.UseCases;
using CREDIT.Auth.Core;
using CREDIT.Auth.Core.Dto.Authentication.OutPut;
using CREDIT.Auth.Core.Entities.Identity;
using CREDIT.Auth.Core.Entities.User;
using CREDIT.Auth.Core.Global;
using CREDIT.Auth.Core.Helpers;
using CREDIT.Auth.Core.Repositories.User;
using CREDIT.Auth.Core.UnitOfWork;
using CREDIT.Auth.Infrastructure.Identity;
using CREDIT.Auth.Core.Dto.SMS;
using CREDIT.Integration.Core.Enum;
using System;
using System.Threading;
using System.Threading.Tasks;
using AuthExceptionEnum = CREDIT.Auth.Core.Enum.AuthExceptionEnum;
using CREDIT.Integration.Application.Services.Interfaces;

namespace CREDIT.Auth.Application.Services.UserService.Queries.StartDeleteAccount
{


    public class StartDeleteAccountQueryHandler : IRequestHandler<StartDeleteAccountQuery, DeteleAccountOutput>
    {
         
        private readonly ApplicationUserManager _userManager;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAuthUtilities _utilities;
        private readonly GlobalInfo _globalInfo;
        private readonly AuthAppSettingsConfiguration _settings;
        private readonly IAuthSmsNotification _smsProvider;

		public StartDeleteAccountQueryHandler(ApplicationUserManager userManager
			, RoleManager<ApplicationRole<string>> roleManager
			, IUnitOfWork unitOfWork
			, GlobalInfo globalInfo
			, IPasswordHasher<ApplicationUser<string>> passwordHasher
			, IUserOTPRepository otpRepository
			, IAuthEmailNotification mailSender
			, AuthAppSettingsConfiguration settings
			, IAuthSmsNotification smsProvider
			, IMailCreator mailCreator
			, IAuthOtpService oTpService
			, IYakeenService YakeenService
			, IUserPasswordService userPasswordService
			//, IMobileVerificationService mobileVerificationService,
			, INafathService service
            , IAuthUtilities utilities)
		{
			this._userManager = userManager;
			this._unitOfWork = unitOfWork;
			this._globalInfo = globalInfo;
			this._settings = settings;
			_smsProvider = smsProvider;
			_utilities = utilities;
		}

        public async Task<DeteleAccountOutput> Handle(StartDeleteAccountQuery request, CancellationToken token)
        {
            DeteleAccountOutput infoOutput = new DeteleAccountOutput();

            var authuser = await _userManager.GetUserByIdAsync(_globalInfo.UserId);
            if (authuser == null)
                throw new AppException(Core.Enum.AuthExceptionEnum.UserNotFound);


            string otp = _utilities.GetOtpRandom().ToString();
            if (!await SendOtpSms(authuser.Id, authuser.ClientId, authuser.Email, authuser.PhoneNumber,
                otp, SMSMethodEnum.DeleteAccount, request.request.ProductType, token))
                throw new AppException(Core.Enum.AuthExceptionEnum.SendSMSFailed);

            if (_settings.Environment.ToLower() != "testing")
            {
                otp = string.Empty;
            }
            return DeteleAccountOutput.Create(Status: true, OTP: otp);
        }

        private async Task<bool> SendOtpSms(string userId, string nin, string email, string mobile, string otp, SMSMethodEnum method, int productType, CancellationToken token)
        {
            try
            {
                UserOTP newOtp = UserOTP.CreateCreditUserOTP(method.ToString(), nin, mobile, email, otp, _settings.Settings.OtpExpiryDateMinutes);

                string otpMessage = string.Empty;
                switch (method)
                {
                    case SMSMethodEnum.RegisterOTP:
                        otpMessage = "SMSVerifyOtpRegister";
                        break;
                    case SMSMethodEnum.ResetPassword:
                    case SMSMethodEnum.ForgetPassword:
                        otpMessage = "SMSForgetResetPassword";
                        break;
                    case SMSMethodEnum.LoginOTP:
                        otpMessage = "SMSLogin";
                        break;
                    case SMSMethodEnum.DeleteAccount:
                        otpMessage = "SMSDeleteAccount";
                        break;
                }
                var smsModel = new AuthSMSRequestDTO
                {
                    PhoneNumber = mobile,
                    ReferenceId = nin,
                    Otp = otp,
                    Email = email,
                    Method = method.ToString(),
                    Module = AppEnum.HomeLoan.ToString(),
                    SmsTemplate = otpMessage,
                    ProductType = productType,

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

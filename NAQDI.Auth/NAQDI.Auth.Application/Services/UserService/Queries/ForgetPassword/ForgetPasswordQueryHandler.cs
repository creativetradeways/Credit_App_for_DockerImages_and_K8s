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
using CREDIT.Auth.Infrastructure.Helpers;
using CREDIT.Auth.Infrastructure.Identity;
using CREDIT.Auth.Core.Dto.SMS;
using CREDIT.Integration.Core.Enum;
using Newtonsoft.Json;
using System;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using AuthExceptionEnum = CREDIT.Auth.Core.Enum.AuthExceptionEnum;
using CREDIT.Integration.Application.Services.Interfaces;
using Credit.Shared.Helpers;

namespace CREDIT.Auth.Application.Services.UserService.Queries.ForgetPassword
{


    public class ForgetPasswordQueryHandler : IRequestHandler<ForgetPasswordQuery, ForgetPasswordOutput>
    {
        private readonly RoleManager<ApplicationRole<string>> _roleManager;
        private readonly ApplicationUserManager _userManager;
        private readonly IUnitOfWork _unitOfWork;
        private readonly GlobalInfo _globalInfo;
        private readonly IAuthEmailNotification _mailSender;
        private readonly AuthAppSettingsConfiguration _settings;
        private readonly IAuthSmsNotification _smsProvider;
        private readonly IMailCreator _mailCreator; 
        private readonly IAuthOtpService _oTpService;
        private readonly IUserPasswordService _userPasswordService; 
        private readonly IYakeenService _YakeenService;
        //private readonly IMobileVerificationService _mobileVerificationService;
        private readonly IAuthUtilities _utilities;
        public ForgetPasswordQueryHandler(ApplicationUserManager userManager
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
            , IAuthUtilities  utilities)
        {
            this._userManager = userManager;
            this._roleManager = roleManager;
            this._unitOfWork = unitOfWork;
            this._globalInfo = globalInfo;
            this._mailSender = mailSender;
            this._settings = settings;
            this._smsProvider = smsProvider;
            this._mailCreator = mailCreator; 
            this._oTpService = oTpService;
            this._userPasswordService = userPasswordService; 
            _YakeenService = YakeenService;
            //_mobileVerificationService = mobileVerificationService;
            _utilities = utilities;
        }

        public async Task<ForgetPasswordOutput> Handle(ForgetPasswordQuery request, CancellationToken token)
        {
            var output = new ForgetPasswordOutput();
            
            // Find user by National ID (ClientId)
            var user = await _userManager.GetUserByNin(request.request.NationalId.Trim());

			var normalizedRequestPhone = NormalizeTo966Format(request.request.MobileNumber);

			// Verify user exists and Mobile Number matches
			if (user == null ||
				user.PhoneNumber != normalizedRequestPhone || 
                user.ClientId != request.request.NationalId.Trim())
            {
                throw new AppException(AuthExceptionEnum.UserNotFound);
            }

            var key = AESEncryption.Encrypt(JsonConvert.SerializeObject(
                      new
                      {
                          CreatedDate = DateTime.Now,
                          ClientId = user.ClientId,
                          PhoneNumber = user.PhoneNumber,
                          //UserId = user.Id
                      }
                  ), _settings.Settings.SecurityManager);

            key = HttpUtility.UrlEncode(key);

            // Generate and send OTP via SMS
            string otp = _utilities.GetOtpRandom().ToString();
            //if (!await SendOtpSms(user.Id, user.ClientId, user.Email, user.PhoneNumber, otp, SMSMethodEnum.ForgetPassword, request.request.ProductType, token))
            //    throw new AppException(AuthExceptionEnum.SendSMSFailed);

            output.Success = true;
            output.Otp = otp;
            output.Key = key;
            return output;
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
                }
                var smsModel = new AuthSMSRequestDTO
                {
                    PhoneNumber = mobile,
                    ReferenceId = nin,
                    Otp = otp,
                    Email = email,
                    Method = method.ToString(),
                    Module = Core.Enum.AppEnum.HomeLoan.ToString(),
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
		private string NormalizeTo966Format(string mobileNumber)
		{
			if (string.IsNullOrWhiteSpace(mobileNumber))
				return string.Empty;

			mobileNumber = mobileNumber.Trim().Replace("+", "");
			
			if (mobileNumber.Length == 8)
				return "9665" + mobileNumber;

			// ✅ Already in full format
			if (mobileNumber.StartsWith("9665"))
				return mobileNumber;

			// ✅ Starts with 05 → remove 0 and add 966
			if (mobileNumber.StartsWith("05"))
				return "966" + mobileNumber.Substring(1);

			// ✅ Starts with 5 (common mobile format)
			if (mobileNumber.StartsWith("5"))
				return "966" + mobileNumber;

			// ✅ Fallback (return as-is)
			return mobileNumber;
		}

	}
}

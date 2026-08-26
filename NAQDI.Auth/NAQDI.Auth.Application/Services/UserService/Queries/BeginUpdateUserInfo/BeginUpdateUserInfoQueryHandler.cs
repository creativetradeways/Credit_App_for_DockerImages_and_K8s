using MediatR;
using Microsoft.AspNetCore.Identity;
using CREDIT.Auth.Core;
using CREDIT.Auth.Core.Dto.Authentication.OutPut;
using CREDIT.Auth.Core.Entities.Identity;
using CREDIT.Auth.Core.Entities.User;
using CREDIT.Auth.Core.Global;
using CREDIT.Auth.Core.Helpers;
using CREDIT.Auth.Core.Repositories.User;
using CREDIT.Auth.Infrastructure.Identity;
using CREDIT.Auth.Core.UnitOfWork;
using CREDIT.Integration.Core.Enum;
using System;
using System.Threading;
using System.Threading.Tasks;
using AuthExceptionEnum = CREDIT.Auth.Core.Enum.AuthExceptionEnum;
using CREDIT.Integration.Core.Dto.Integeration.MobileVerification.InPut;
using CREDIT.Integration.Core.Dto.Integeration.MobileVerification.OutPut;
using CREDIT.Integration.Core.Dto.IDto;
using CREDIT.Auth.Core.Dto.SMS;
using CREDIT.Integration.Application.Services.Interfaces;
using Credit.Shared.Enum;

namespace CREDIT.Auth.Application.Services.UserService.Queries.BeginUpdateUserInfo
{


    public class BeginUpdateUserInfoQueryHandler : IRequestHandler<BeginUpdateUserInfoQuery, BeginUpdateUserInfoOutput>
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
        private readonly IMobileVerificationService _mobileVerificationService;
        private readonly INafathService _service;
        private readonly IAuthUtilities _utilities;

		public BeginUpdateUserInfoQueryHandler(ApplicationUserManager userManager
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
			, IMobileVerificationService mobileVerificationService
			, INafathService service
            , IAuthUtilities utilities)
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
			_mobileVerificationService = mobileVerificationService;
			_service = service;
			_utilities = utilities;
		}

		public async Task<BeginUpdateUserInfoOutput> Handle(BeginUpdateUserInfoQuery request, CancellationToken token)
        {
            BeginUpdateUserInfoOutput infoOutput = new BeginUpdateUserInfoOutput();

            var authuser = await _userManager.GetUserByIdAsync(_globalInfo.UserId);
            if (!authuser.EmailConfirmed)
                throw new AppException(Core.Enum.AuthExceptionEnum.UserEmailNotconfirmed);

            BaseOutput<MobileVerificationOutPutDTO> verifyMobileResponse = null;
            var requestedPhone = CompletePhoneNumber(request.request?.UserPhone.Trim());
            var currentPhone = CompletePhoneNumber(authuser.PhoneNumber.Trim());

			var isPhoneChanged = !string.Equals(requestedPhone, currentPhone, StringComparison.Ordinal);
			var isEmailChanged = !string.Equals(request.request.UserMail, authuser.Email, StringComparison.OrdinalIgnoreCase);

			if (isPhoneChanged && authuser.ClientId != "2130635150" && authuser.ClientId != "2592431460")
            {
                verifyMobileResponse = await _mobileVerificationService.VerifyMobileNumber(MobileVerificationInPutDTO.Create(id: authuser.ClientId, mobile: request.request.UserPhone), token);

                if (!verifyMobileResponse.Result.isOwner)
                    throw new AppException(AuthExceptionEnum.PhoneNoNotBelongToUser, authuser.UserName);
            }

			await ValidateUniquenessAsync(request, authuser);

			if (!isPhoneChanged && !isEmailChanged)
			{
				infoOutput.Status = false;
				return infoOutput;
			}

			string otp = _utilities.GetOtpRandom().ToString();

            var mail = (request.request?.UserMail is null) ? authuser.Email : request.request.UserMail;
            var phone = (request.request?.UserPhone is null) ? authuser.PhoneNumber : request.request.UserPhone;

            if(authuser.ClientId != "2130635150" && authuser.ClientId != "2592431460")
            await SendOtpSms(authuser.Id, authuser.ClientId, mail, phone, otp, SMSMethodEnum.UpdateUserInfo, 1, token); //todo: dynamic product type

            infoOutput.Otp = otp;
            infoOutput.Status = true;
            return infoOutput;
        }

        private string CompletePhoneNumber(string v)
        {
            if (v.Length == 9)
            {
                return v;
            }
            else
            {
                return v.Substring(3, 9);
            }
        }
		private async Task ValidateUniquenessAsync(BeginUpdateUserInfoQuery request, ApplicationUser<string> currentUser)
		{
            var repeatedUser = await _userManager.GetUser(request.request.UserMail, request.request.UserPhone, null, Constants.CreditUserType);
            if (repeatedUser != null && repeatedUser.Id != _globalInfo.UserId && repeatedUser.PhoneNumber == request.request.UserPhone)
                throw new AppException(AuthExceptionEnum.PhoneRegestiredWithAnotherClient, currentUser.ClientId);

            if (repeatedUser != null && repeatedUser.Id != _globalInfo.UserId && repeatedUser.Email.ToLower() == request.request?.UserMail?.ToLower())
                throw new AppException(AuthExceptionEnum.MailRegestiredWithAnotherClient, currentUser.UserName);
        }

		private async Task<bool> SendOtpSms(string userId, string nin, string email, string mobile, string otp, SMSMethodEnum method, int productType, CancellationToken token)
        {
            try
            {
                UserOTP newOtp = UserOTP.CreateCreditUserOTP(method.ToString(), nin, mobile, email, otp, _settings.Settings.OtpExpiryDateMinutes);

                string template = string.Empty;
                switch (method)
                {
                    case SMSMethodEnum.RegisterOTP:
						template = "SMSVerifyOtpRegister";
                        break;
                    case SMSMethodEnum.ResetPassword:
                    case SMSMethodEnum.ForgetPassword:
						template = "SMSForgetResetPassword";
                        break;
                    case SMSMethodEnum.LoginOTP:
						template = "SMSLogin";
                        break;
                    case SMSMethodEnum.UpdateUserInfo:
						template = "SMSUpdateUserInfo";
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
                    SmsTemplate = template,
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

using Credit.Shared.Helpers;
using CREDIT.Auth.Application.Services.UseCases;
using CREDIT.Auth.Core;
using CREDIT.Auth.Core.Dto.Authentication.OutPut;
using CREDIT.Auth.Core.Dto.Integeration.Email;
using CREDIT.Auth.Core.Dto.SMS;
using CREDIT.Auth.Core.Entities.Identity;
using CREDIT.Auth.Core.Entities.User;
using CREDIT.Auth.Core.Enum;
using CREDIT.Auth.Core.Global;
using CREDIT.Auth.Core.Helpers;
using CREDIT.Auth.Core.Repositories.User;
using CREDIT.Auth.Core.UnitOfWork;
using CREDIT.Auth.Infrastructure.Helpers;
using CREDIT.Auth.Infrastructure.Identity;
using CREDIT.Auth.Infrastructure.Notification;
using CREDIT.Core.Entities.Approval;
using CREDIT.Core.Entities.Lookups;
using CREDIT.Core.Enum;
using CREDIT.Integration.Application.Services.Interfaces;
using CREDIT.Integration.Core.Enum;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using AuthExceptionEnum = CREDIT.Auth.Core.Enum.AuthExceptionEnum;

namespace CREDIT.Auth.Application.Services.UserService.Queries.GenerateForgetPasswordUserOtp
{


    public class GenerateForgetPasswordUserOtpQueryHandler : IRequestHandler<GenerateForgetPasswordUserOtpQuery, GenerateForgetPasswordUserOtpOutPut>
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
        public GenerateForgetPasswordUserOtpQueryHandler(ApplicationUserManager userManager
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

        public async Task<GenerateForgetPasswordUserOtpOutPut> Handle(GenerateForgetPasswordUserOtpQuery request, CancellationToken token)
        {
            var key = !string.IsNullOrEmpty(request.request.Key) ? HttpUtility.UrlDecode(request.request.Key) : null;
            if (string.IsNullOrEmpty(key) || key.Length < 16)
                throw new AppException(AuthExceptionEnum.KeyNotValid);
            string decryptedKey;
            try
            {
                decryptedKey = AESEncryption.Decrypt(key, _settings.Settings.SecurityManager);
            }
            catch
            {
                throw new AppException(AuthExceptionEnum.KeyNotValid);
            }

            if (string.IsNullOrEmpty(decryptedKey))
                throw new AppException(AuthExceptionEnum.KeyNotValid);

            var result = JsonConvert.DeserializeObject<AuthEmailModelDto>(decryptedKey) ?? throw new AppException(AuthExceptionEnum.KeyNotValid);
            //if (DateTime.Now > result.CreatedDate.Value.AddHours(_settings.Settings.ForgetpasswordEmailExpiry))
            //    throw new AppException(AuthExceptionEnum.EmailExpired);

            var user = await _userManager.GetUserByNin(result.ClientId);
            if (user == null)
                throw new AppException(AuthExceptionEnum.UserNotFound);

            string otp = _utilities.GetOtpRandom().ToString();
            if (!await SendOtpSms(user.Id, user.ClientId, user.Email, user.PhoneNumber, otp, SMSMethodEnum.ForgetPassword, request.request.ProductType, token))
                throw new AppException(AuthExceptionEnum.SendSMSFailed);

	//		var model = CREDIT.Auth.Core.Dto.Email.Input.AuthSendEmailInputDto.Create(
	//  Lang: GlobalInfo.lang,
	// UserId: user.Id,
	// QuotationNo: "",
	// CreateionDate: "",
	// Status: "",
	// Type: ProductTypeEnum.PersonalLoan.ToString(),
	// Provider: "",
	// Method: EN_MailMethodsEnum.ConfirmPasswordChange,
	// To: user.Email,
	// ClientId: user.ClientId,
	// ProductTypeId: request.request.ProductType,
	// Token: ""//,
	//		  //  Message: ""
	//);

	//		await _mailSender.SendMailAsync(model, token);

			if (_settings.Environment.ToLower() != "testing")
            {
                otp = string.Empty;
            }
            return GenerateForgetPasswordUserOtpOutPut.Create(OTP: otp, Status: true);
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

    }
}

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
using CREDIT.Core.Enum;
using CREDIT.Auth.Core.Dto.SMS;
using CREDIT.Integration.Core.Enum;
using System;
using System.Threading;
using System.Threading.Tasks;
using AuthExceptionEnum = CREDIT.Auth.Core.Enum.AuthExceptionEnum;
using CREDIT.Integration.Application.Services.Interfaces;

namespace CREDIT.Auth.Application.Services.UserService.Queries.ResendOtp
{


    public class ResendOtpQueryHandler : IRequestHandler<ResendOtpQuery, ResendOTPOutput>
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
        public ResendOtpQueryHandler(ApplicationUserManager userManager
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
            //_mobileVerificationService = mobileVerificationService;
            _utilities = utilities;
        }

        public async Task<ResendOTPOutput> Handle(ResendOtpQuery request, CancellationToken token)
        {
            var output = new ResendOTPOutput();
            string otp = default(string);
            if (request.request.Method == SMSMethodEnum.RegisterOTP)
            {
                if (!await _oTpService.CanGetOtp(request.request.ClientId, request.request.PhoneNumber, token))
                    throw new AppException(AuthExceptionEnum.OTPAfterOneMinute);

                otp = _utilities.GetOtpRandom().ToString();
                if (!await SendOtpSms(null, null, null, request.request.PhoneNumber, otp, request.request.Method, request.request.ProductType, token))
                    throw new AppException(AuthExceptionEnum.SendSMSFailed);
            }
            else
            {
                var user = await _userManager.GetUserByNin(request.request.ClientId);

                if (user == null)
                    throw new AppException(AuthExceptionEnum.UserNotFound);
                if (!await _oTpService.CanGetOtp(request.request.ClientId, user.PhoneNumber, token))
                    throw new AppException(AuthExceptionEnum.OTPAfterOneMinute);


                var model = CREDIT.Auth.Core.Dto.Email.Input.AuthSendEmailInputDto.Create(
                  Lang: GlobalInfo.lang,
                 UserId: user.Id,
                 QuotationNo: "",
                 CreateionDate: "",
                 Status: "",
                 Type: ProductTypeEnum.PersonalLoan.ToString(),
                 Provider: "",
                 Method: EN_MailMethodsEnum.ResendOTP,
                 To: user.Email,
                 ClientId: user.ClientId,
                 ProductTypeId: request.request.ProductType,
                 Token: ""//,
                 //Message: ""
                );

                await _mailSender.SendMailAsync(model, token);

                otp = _utilities.GetOtpRandom().ToString();
                if (!await SendOtpSms(user.Id, user.ClientId, user.Email, user.PhoneNumber, otp, request.request.Method, request.request.ProductType, token))
                    throw new AppException(AuthExceptionEnum.SendSMSFailed);
            }
            if (_settings.Environment.ToLower() == "testing")
            {
                output.OTP = otp;
            }
            output.Success = true;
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

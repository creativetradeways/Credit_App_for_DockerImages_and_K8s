using MediatR;
using Microsoft.AspNetCore.Identity;
using CREDIT.Auth.Application.Services.Ticket.Queries.SentToUser;
using CREDIT.Auth.Application.Services.UseCases;
using CREDIT.Auth.Application.Services.UserService.Queries.IsExpiredForgetPasswordLink;
using CREDIT.Auth.Core;
using CREDIT.Auth.Core.Dto.Authentication.OutPut;
using CREDIT.Auth.Core.Dto.Integeration.Email;
using CREDIT.Auth.Core.Entities.Identity;
using CREDIT.Auth.Core.Global;
using CREDIT.Auth.Core.Repositories.User;
using CREDIT.Auth.Infrastructure.Helpers;
using CREDIT.Auth.Infrastructure.Identity;
using CREDIT.Auth.Infrastructure.Notification;
using CREDIT.Core.Entities.Approval;
using CREDIT.Core.Entities.Lookups;
using CREDIT.Core.Enum;
using CREDIT.Auth.Core.UnitOfWork;
using CREDIT.Integration.Core.Enum;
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
using CREDIT.Auth.Core.Helpers;
using CREDIT.Integration.Application.Services.Interfaces;
using Credit.Shared.Helpers;

namespace CREDIT.Auth.Application.Services.UserService.Commands.CompleteForgetPassword
{


    public class CompleteForgetPasswordCommandHandler : IRequestHandler<CompleteForgetPasswordCommand, CompleteForgetPasswordOutput>
    {
        private readonly RoleManager<ApplicationRole<string>> _roleManager;
        private readonly ApplicationUserManager _userManager;
        private readonly IUnitOfWork _unitOfWork;
        private readonly GlobalInfo _globalInfo;
        private readonly IAuthEmailNotification _mailSender;
        private readonly AuthAppSettingsConfiguration _settings; 
        private readonly IAuthSmsNotification _smsProvider;
        private readonly IMailCreator _mailCreator;
        private readonly IMediator _mediator;
        private readonly IAuthOtpService _oTpService;
        private readonly IUserPasswordService _userPasswordService;
      
        private readonly IYakeenService _YakeenService;
        //private readonly IMobileVerificationService _mobileVerificationService;
        private readonly INafathService _service;
        public CompleteForgetPasswordCommandHandler(ApplicationUserManager userManager
            , RoleManager<ApplicationRole<string>> roleManager
            , IUnitOfWork unitOfWork
            , GlobalInfo globalInfo
            , IPasswordHasher<ApplicationUser<string>> passwordHasher
            , IUserOTPRepository otpRepository
            , IAuthEmailNotification mailSender
            , AuthAppSettingsConfiguration settings 
            , IAuthSmsNotification smsProvider
            , IMailCreator mailCreator
            , IMediator mediator
            , IAuthOtpService oTpService 
            , IYakeenService YakeenService
            , IUserPasswordService userPasswordService
            //, IMobileVerificationService mobileVerificationService,
             , INafathService service)
        {
            this._userManager = userManager;
            this._roleManager = roleManager;
            this._unitOfWork = unitOfWork;
            this._globalInfo = globalInfo;
            this._mailSender = mailSender;
            this._settings = settings; 
            this._smsProvider = smsProvider;
            this._mailCreator = mailCreator;
            _mediator = mediator;
            this._oTpService = oTpService;
            this._userPasswordService = userPasswordService; 
            _YakeenService = YakeenService;
            //_mobileVerificationService = mobileVerificationService;
            _service = service;
        }
        public async Task<CompleteForgetPasswordOutput> Handle(CompleteForgetPasswordCommand request, CancellationToken token)
        {
            var output = new CompleteForgetPasswordOutput();
            var key = !string.IsNullOrEmpty(request.request.Key) ? HttpUtility.UrlDecode(request.request.Key) : null;

            var decryptedKey = key != null ? AESEncryption.Decrypt(key, _settings.Settings.SecurityManager) : null;
            if (decryptedKey == null)            
                throw new AppException(AuthExceptionEnum.KeyNotValid);
            
            var result = JsonConvert.DeserializeObject<AuthEmailModelDto>(decryptedKey);
            if (DateTime.Now > result.CreatedDate.Value.AddHours(_settings.Settings.ForgetpasswordEmailExpiry))
                throw new AppException(AuthExceptionEnum.EmailExpired);

            // Find user by National ID (ClientId) from the key
            var nationalId = result.ClientId;
            if (string.IsNullOrEmpty(nationalId))
                throw new AppException(AuthExceptionEnum.KeyNotValid);
                
            var user = await _userManager.GetUserByNin(nationalId);
            
            // Verify the user exists and Phone Number matches
            if (user == null || 
                user.ClientId != nationalId.Trim() || 
                user.PhoneNumber != result.PhoneNumber)
            {
                throw new AppException(AuthExceptionEnum.UserNotFound);
            }

            if (await _userPasswordService.CheckIsOldPassword(request.request.ConfirmPassword, user.Id, token))
                throw new AppException(AuthExceptionEnum.PasswordAlreayUsed);

			await _oTpService.CheckCreditUserOtpIsVerified(SMSMethodEnum.ForgetPassword, user.PhoneNumber, request.request.OTP.Trim(), user.ClientId, token);

			string code = _userManager.GeneratePasswordResetTokenAsync(user).Result;
            var res = _userManager.ResetPasswordAsync(user, code, request.request.Password).Result;
            if (!res.Succeeded)
            {
                if (res.Errors.ToList()[0].Code == "PasswordTooShort")
                    throw new AppException(AuthExceptionEnum.PasswordFormatNotValid);

                if (res.Errors.ToList()[0].Code == "PasswordRequiresUpper")
                    throw new AppException(AuthExceptionEnum.PasswordRequiresUpper);

                if (res.Errors.ToList()[0].Code == "PasswordRequiresNonAlphanumeric")
                    throw new AppException(AuthExceptionEnum.PasswordRequiresNonAlphanumeric);

                if (res.Errors.ToList()[0].Code == "PasswordRequiresDigit")
                    throw new AppException(AuthExceptionEnum.PasswordRequiresDigit);
                throw new AppException(AuthExceptionEnum.RecordUpdateFailed);
            }

            user.LockoutEnd = null;
            await _userManager.UpdateAsync(user);

            var model = CREDIT.Auth.Core.Dto.Email.Input.AuthSendEmailInputDto.Create(
                  Lang: GlobalInfo.lang,
                 UserId: user.Id,
                 QuotationNo: "",
                 CreateionDate: "",
                 Status: "",
                 Type: ProductTypeEnum.PersonalLoan.ToString(),
                 Provider: "",
                 Method: EN_MailMethodsEnum.ConfirmPasswordChange,
                 To: user.Email,
                 ClientId: user.ClientId,
                 ProductTypeId: request.request.ProductType,
                 Token: ""//,
               //  Message: ""
                );

            await _mailSender.SendMailAsync(model, token);


            output.Success = true;
            var messageNotification_ar = $"عزيزي {user.Email}" +
                $"لقد تم تغيير كلمة السر الخاصة بك في منصة كردت بنجاح في {DateTime.Today.DayOfWeek} {DateTime.Now.Date} ";

            var messageNotification_en = $"Dear {user.Email} The password for your CREDIT account has been changed successfully on {DateTime.Today.DayOfWeek} {DateTime.Now.Date}";

            await _mediator.Send(new  SentToUserQuery(messageNotification_ar, messageNotification_en, user.Id, Notification_Type.PasswordChanged.GetHashCode(),"",""), token);
            await _unitOfWork.CompleteAsync(token);
            return output;
        }
    }
}

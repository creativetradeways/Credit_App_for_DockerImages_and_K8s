using MediatR;
using Microsoft.AspNetCore.Identity;
using CREDIT.Auth.Application.Services.Ticket.Queries.SentToUser;
using CREDIT.Auth.Application.Services.UseCases;
using CREDIT.Auth.Core;
using CREDIT.Auth.Core.Dto.Authentication.OutPut;
using CREDIT.Auth.Core.Entities.Identity;
using CREDIT.Auth.Core.Enum;
using CREDIT.Auth.Core.Global;
using CREDIT.Auth.Core.Repositories.User;
using CREDIT.Auth.Core.UnitOfWork;
using CREDIT.Auth.Infrastructure.Identity;
using CREDIT.Integration.Core.Enum;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AuthExceptionEnum = CREDIT.Auth.Core.Enum.AuthExceptionEnum;
using CREDIT.Auth.Core.Helpers;
using CREDIT.Integration.Application.Services.Interfaces;

namespace CREDIT.Auth.Application.Services.UserService.Commands.CompleteResetPassword
{


    public class CompleteResetPasswordCommandHandler : IRequestHandler<CompleteResetPasswordCommand, CompleteResetPasswordOutput>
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
        public CompleteResetPasswordCommandHandler(ApplicationUserManager userManager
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
        public async Task<CompleteResetPasswordOutput> Handle(CompleteResetPasswordCommand request, CancellationToken token)
        {
            var output = new CompleteResetPasswordOutput();
            var user = await _userManager.FindByIdAsync(_globalInfo.UserId);
            if (user == null)
                throw new AppException(AuthExceptionEnum.UserNotFound);

            if (!await _userManager.CheckPasswordAsync(user, request.request.OldPassword))
                throw new AppException(AuthExceptionEnum.WrongCredentials);

            if (await _userPasswordService.CheckIsOldPassword(request.request.NewPassword, user.Id, token))
                throw new AppException(AuthExceptionEnum.PasswordAlreayUsed);

          //  await _oTpService.VerifyCreditUserOtp(SMSMethodEnum.ResetPassword, user.PhoneNumber, request.request.OTP, user.ClientId, token);

            var result = await _userManager.ChangePasswordAsync(user, request.request.OldPassword, request.request.NewPassword);
            if (!result.Succeeded)
            {
                if (result.Errors.ToList()[0].Code == "PasswordTooShort")
                    throw new AppException(AuthExceptionEnum.PasswordFormatNotValid);

                if (result.Errors.ToList()[0].Code == "PasswordRequiresUpper")
                    throw new AppException(AuthExceptionEnum.PasswordRequiresUpper);

                if (result.Errors.ToList()[0].Code == "PasswordRequiresNonAlphanumeric")
                    throw new AppException(AuthExceptionEnum.PasswordRequiresNonAlphanumeric);

                if (result.Errors.ToList()[0].Code == "PasswordRequiresDigit")
                    throw new AppException(AuthExceptionEnum.PasswordRequiresDigit);

                throw new AppException(AuthExceptionEnum.RecordUpdateFailed);
            }

            var model = CREDIT.Auth.Core.Dto.Email.Input.AuthSendEmailInputDto.Create(
                  Lang: GlobalInfo.lang,
                 UserId: user.Id,
                 QuotationNo: "",
                 CreateionDate: "",
                 Status: "",
                 Type: CREDIT.Core.Enum.ProductTypeEnum.PersonalLoan.ToString(),
                 Provider: "",
                 Method: EN_MailMethodsEnum.ConfirmPasswordChange,
                 To: user.Email,
                 ClientId: user.ClientId,
                 ProductTypeId: request.request.ProductType,
                 Token: ""//,
              //   Message: ""
                );
            await _mailSender.SendMailAsync(model, token);

            await _unitOfWork.CompleteAsync(token);
            output.Status = true;
            await _unitOfWork.CompleteAsync(token);

            var messageNotification_ar = $"Dear {user.Email} The password for your CREDIT account has been changed successfully on {DateTime.Now}";
            var messageNotification_en = $"Dear {user.Email} The password for your CREDIT account has been changed successfully on {DateTime.Now}";

            await _mediator.Send(new  SentToUserQuery(messageNotification_ar, messageNotification_en, user.Id, Notification_Type.PasswordChanged.GetHashCode(),"",""), token);
            return output;
        }
    }
}

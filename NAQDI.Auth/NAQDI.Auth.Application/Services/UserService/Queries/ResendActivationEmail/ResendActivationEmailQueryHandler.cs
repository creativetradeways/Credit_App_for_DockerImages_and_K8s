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
using CREDIT.Auth.Infrastructure.Helpers;
using CREDIT.Auth.Infrastructure.Identity;
using CREDIT.Integration.Core.Enum;
using Newtonsoft.Json;
using System;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using AuthExceptionEnum = CREDIT.Auth.Core.Enum.AuthExceptionEnum;
using CREDIT.Auth.Core.Helpers;
using CREDIT.Integration.Application.Services.Interfaces;
using Credit.Shared.Helpers;

namespace CREDIT.Auth.Application.Services.UserService.Queries.ResendActivationEmail
{


    public class ResendActivationEmailQueryHandler : IRequestHandler<ResendActivationEmailQuery, ResendActivateEmailOutput>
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
        public ResendActivationEmailQueryHandler(ApplicationUserManager userManager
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

        public async Task<ResendActivateEmailOutput> Handle(ResendActivationEmailQuery request, CancellationToken token)
        {
            var result = new ResendActivateEmailOutput();
            var user = await _userManager.GetUserByNin(request.request.ClientId);
            if (user == null)
            {
                throw new AppException(AuthExceptionEnum.UserNotFound);
            }

            var key = AESEncryption.Encrypt(JsonConvert.SerializeObject(
                        new
                        {
                            UserId = user.Id,
                            CreatedDate = DateTime.Now,
                            ClientId = user.ClientId,
                            UserEmail = user.Email,
                        }
                    ), _settings.Settings.SecurityManager);
            key = HttpUtility.UrlEncode(key);

            var model = CREDIT.Auth.Core.Dto.Email.Input.AuthSendEmailInputDto.Create(
                  Lang: GlobalInfo.lang,
                 UserId: user.Id,
                 QuotationNo: "",
                 CreateionDate: "",
                 Status: "",
                 Type: CREDIT.Core.Enum.ProductTypeEnum.PersonalLoan.ToString(),
                 Provider: "",
                 Method: EN_MailMethodsEnum.ActivationEmail,
                 To: user.Email,
                 ClientId: user.ClientId,
                 ProductTypeId: request.request.ProductType,
                 Token: key//,
                 //Message: ""
                );
            await _mailSender.SendMailAsync(model, token);

            var messageNotification_ar = $"عزيزي {user.UserName}  لقد إستلمت بريد إلكتروني لتفعيل حسابك في منصة كردت.";
            var messageNotification_en = $"Dear {user.UserName} you received email through this email {user.Email} to reactivate your account";

            await _mediator.Send(new SentToUserQuery(messageNotification_ar, messageNotification_en, user.Id, Notification_Type.ReactivateAccount.GetHashCode()), token);
            result.Success = true;
            result.Key = key;
            return result;
        }
    }
}

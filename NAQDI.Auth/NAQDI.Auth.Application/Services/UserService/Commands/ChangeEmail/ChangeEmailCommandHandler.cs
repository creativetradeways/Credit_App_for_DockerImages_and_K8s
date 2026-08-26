using MediatR;
using Microsoft.AspNetCore.Identity;
using CREDIT.Auth.Application.Services.UseCases;
using CREDIT.Auth.Core;
using CREDIT.Auth.Core.Dto.Authentication.OutPut;
using CREDIT.Auth.Core.Dto.Integeration.Email;
using CREDIT.Auth.Core.Entities.Identity;
using CREDIT.Auth.Core.Enum;
using CREDIT.Auth.Core.Global;
using CREDIT.Auth.Core.Helpers;
using CREDIT.Auth.Core.Repositories.User;
using CREDIT.Auth.Core.UnitOfWork;
using CREDIT.Auth.Infrastructure.Helpers;
using CREDIT.Auth.Infrastructure.Identity;
using CREDIT.Auth.Core.Dto.SMS;
using Newtonsoft.Json;
using System;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using CREDIT.Integration.Application.Services.Interfaces;
using Credit.Shared.Helpers;

namespace CREDIT.Auth.Application.Services.UserService.Commands.ChangeEmail
{


    public class ActivateEmailCommandHandler : IRequestHandler<ChangeEmailCommand, ActivateEmailOutput>
    {
      
        private readonly RoleManager<ApplicationRole<string>> _roleManager;
        private readonly ApplicationUserManager _userManager;
        private readonly IUnitOfWork _unitOfWork;
        private readonly GlobalInfo _globalInfo;
        private readonly IAuthEmailNotification _mailSender;
        private readonly AuthAppSettingsConfiguration _settings;
        private readonly IAuthUtilities _utilities;
        private readonly IAuthSmsNotification _smsProvider;
        private readonly IMailCreator _mailCreator; 
        private readonly IAuthOtpService _oTpService;
        private readonly IUserPasswordService _userPasswordService;
    
        private readonly IYakeenService _YakeenService;
        //private readonly IMobileVerificationService _mobileVerificationService;
        private readonly INafathService _service;
        public ActivateEmailCommandHandler(ApplicationUserManager userManager
            , RoleManager<ApplicationRole<string>> roleManager
            , IUnitOfWork unitOfWork
            , GlobalInfo globalInfo
            , IPasswordHasher<ApplicationUser<string>> passwordHasher
            , IUserOTPRepository otpRepository
            , IAuthEmailNotification mailSender
            , AuthAppSettingsConfiguration settings
            , IAuthUtilities utilities
            , IAuthSmsNotification smsProvider
            , IMailCreator mailCreator 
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
            this._utilities = utilities;
            this._smsProvider = smsProvider;
            this._mailCreator = mailCreator; 
            this._oTpService = oTpService;
            this._userPasswordService = userPasswordService;           
            _YakeenService = YakeenService;
            //_mobileVerificationService = mobileVerificationService;
            _service = service;
        }
        public async Task<ActivateEmailOutput> Handle(ChangeEmailCommand request, CancellationToken token)
        {
            var result = new ActivateEmailOutput();
            var decryptedKey = JsonConvert.DeserializeObject<AuthEmailModelDto>(
                AESEncryption.Decrypt(HttpUtility.UrlDecode(request.request.Key), _settings.Settings.SecurityManager));

            if (decryptedKey.CreatedDate.Value.AddHours(_settings.Settings.ActivateEmailExpiry) < DateTime.Now)
                throw new AppException(AuthExceptionEnum.EmailExpired);

            if (decryptedKey.UserEmail == null)
                throw new AppException(AuthExceptionEnum.UserNotFound);

            var user = await _userManager.FindByNameAsync(decryptedKey.UserEmail);
            if (user == null)
                throw new AppException(AuthExceptionEnum.UserNotFound);

            user.EmailConfirmed = true;

            var res = await _userManager.UpdateAsync(user);
            if (!res.Succeeded)
                throw new AppException(AuthExceptionEnum.RecordUpdateFailed);

            var model = CREDIT.Auth.Core.Dto.Email.Input.AuthSendEmailInputDto.Create
                (
                  Lang: "En",
                 UserId: user.Id,
                 QuotationNo: "",
                 CreateionDate: "",
                 Status: "",
                 Type: CREDIT.Core.Enum.ProductTypeEnum.PersonalLoan.ToString(),
                 Provider: "",
                 Method: Integration.Core.Enum.EN_MailMethodsEnum.EmailActivated,
                 To: user.Email,
                 ClientId: user.ClientId,
                 ProductTypeId: request.request.ProductType,
                 Token: ""//,
               //  Message: ""
                );
            await _mailSender.SendMailAsync(model, token);

            var smsModel = new AuthSMSRequestDTO
            {
                PhoneNumber = user.PhoneNumber,
                ReferenceId = user.ClientId,
                Method = string.Empty,
                Otp = string.Empty,
                Email = user.Email,
                SmsTemplate = "SMSEmailActivation",
                Module = string.Empty,
                ProductType = request.request.ProductType
            };
            var smsOutput = await _smsProvider.SendSmsAsync(smsModel, token);

            result.Success = true;
            return result;
        }
    }
}

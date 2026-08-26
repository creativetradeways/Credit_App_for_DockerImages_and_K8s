using MediatR;
using Microsoft.AspNetCore.Identity;
using CREDIT.Auth.Application.Services.UseCases;
using CREDIT.Auth.Core;
using CREDIT.Auth.Core.Dto.IDto;
using CREDIT.Auth.Core.Dto.Integeration.Email;
using CREDIT.Auth.Core.Entities.Identity;
using CREDIT.Auth.Core.Global;
using CREDIT.Auth.Core.Repositories.User;
using CREDIT.Auth.Core.UnitOfWork;
using CREDIT.Auth.Infrastructure.Helpers;
using CREDIT.Auth.Infrastructure.Identity;
using Newtonsoft.Json;
using System;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using AuthExceptionEnum = CREDIT.Auth.Core.Enum.AuthExceptionEnum;
using CREDIT.Auth.Core.Helpers;
using CREDIT.Integration.Application.Services.Interfaces;
using Credit.Shared.Helpers;

namespace CREDIT.Auth.Application.Services.UserService.Queries.IsExpiredForgetPasswordLink
{


    public class IsExpiredForgetPasswordLinkQueryHandler : IRequestHandler<IsExpiredForgetPasswordLinkQuery, BaseOutput<bool>>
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
        private readonly INafathService _service;
        public IsExpiredForgetPasswordLinkQueryHandler(ApplicationUserManager userManager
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
            this._oTpService = oTpService;
            this._userPasswordService = userPasswordService; 
            _YakeenService = YakeenService;
            //_mobileVerificationService = mobileVerificationService;
            _service = service;
        }

        public async Task<BaseOutput<bool>> Handle(IsExpiredForgetPasswordLinkQuery request, CancellationToken token)
        {
            var output = new BaseOutput<bool>();
            var t = !string.IsNullOrEmpty(request.key) ? HttpUtility.UrlDecode(request.key) : null;

            var decryptedKey = token != null ? AESEncryption.Decrypt(t, _settings.Settings.SecurityManager) : null;
            if (decryptedKey == null)
            {
                throw new AppException(AuthExceptionEnum.KeyNotValid);
            }
            var result = JsonConvert.DeserializeObject<AuthEmailModelDto>(decryptedKey);

            if (DateTime.Now > result.CreatedDate.Value.AddHours(_settings.Settings.ForgetpasswordEmailExpiry))
                throw new AppException(AuthExceptionEnum.EmailExpired);

            output.ErrorCode = BaseOutput<bool>.ErrorCodes.Success;
            output.Result = true;
            return output;
        }
    }
}

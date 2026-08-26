using MediatR;
using Microsoft.AspNetCore.Identity;
using CREDIT.Auth.Application.Services.UseCases;
using CREDIT.Auth.Core;
using CREDIT.Auth.Core.Dto.Authentication.OutPut;
using CREDIT.Auth.Core.Entities.Identity;
using CREDIT.Auth.Core.Global;
using CREDIT.Auth.Core.Repositories.User;
using CREDIT.Auth.Core.UnitOfWork;
using CREDIT.Auth.Infrastructure.Identity;
using System.Threading;
using System.Threading.Tasks;
using AuthExceptionEnum = CREDIT.Auth.Core.Enum.AuthExceptionEnum;
using CREDIT.Auth.Core.Helpers;
using CREDIT.Integration.Application.Services.Interfaces;

namespace CREDIT.Auth.Application.Services.UserService.Queries.GetUserInfo
{


    public class GetUserInfoQueryHandler : IRequestHandler<GetUserInfoQuery, GetUserInfoOutput>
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
        public GetUserInfoQueryHandler(ApplicationUserManager userManager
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

        public async Task<GetUserInfoOutput> Handle(GetUserInfoQuery request, CancellationToken token)
        {
            var user = await _userManager.GetUserByIdAsync(_globalInfo.UserId);
            if (user == null)
                throw new AppException(AuthExceptionEnum.UserNotFound);


            var yakeenClient = await _YakeenService.GetYakeenClient(user.ClientId, token);
            GetUserInfoOutput getUserInfo = GetUserInfoOutput.Create
             (
                UserMail: user.Email,
                UserName: yakeenClient is null ? string.Empty : yakeenClient?.FirstNameT + " " + yakeenClient?.FatherNameT,
                UserPhone: user?.PhoneNumber?.Substring(4, 8),
                EmailConfirmed: user.EmailConfirmed
            );
            return getUserInfo;
        }
    }
}

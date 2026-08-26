using MediatR;
using Microsoft.AspNetCore.Identity;
using CREDIT.Auth.Application.Services.UseCases;
using CREDIT.Auth.Application.Services.UserService.Queries.IsExpiredForgetPasswordLink;
using CREDIT.Auth.Core;
using CREDIT.Auth.Core.Dto.Authentication.OutPut;
using CREDIT.Auth.Core.Dto.IDto;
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
using ExceptionEnum = CREDIT.Auth.Core.Enum.AuthExceptionEnum;
using CREDIT.Auth.Core.Helpers;
using CREDIT.Integration.Application.Services.Interfaces;

namespace CREDIT.Auth.Application.Services.UserService.Queries.CheckUserPassword
{


    public class CheckUserPasswordQueryHandler : IRequestHandler<CheckUserPasswordQuery, BaseOutput<bool>>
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
        public CheckUserPasswordQueryHandler(ApplicationUserManager userManager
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

   

        public async Task<BaseOutput<bool>> Handle(CheckUserPasswordQuery request, CancellationToken cancellationToken)
        {
            BaseOutput<bool> output = new BaseOutput<bool>();
            var user = await _userManager.FindByIdAsync(_globalInfo.UserId);
            var res = await _userManager.CheckPasswordAsync(user, request.Password);
            output.Result = res;
            if (res)
            {
                output.ErrorCode = BaseOutput<bool>.ErrorCodes.Success;
                output.ErrorDescription = "Sucess";
            }
            else
            {
                output.ErrorDescription = "Not Matched Password";
                output.ErrorCode = BaseOutput<bool>.ErrorCodes.Failed;
            }
            return output;
        }
    }
}

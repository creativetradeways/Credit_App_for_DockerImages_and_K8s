using MediatR;
using Microsoft.AspNetCore.Hosting;
using CREDIT.Auth.Core;
using CREDIT.Auth.Core.Dto.Authentication.OutPut;
using CREDIT.Auth.Core.Entities.User;
using CREDIT.Auth.Core.Global;
using CREDIT.Auth.Core.Helpers;
using CREDIT.Auth.Core.UnitOfWork;
using CREDIT.Auth.Infrastructure.Identity;
using CREDIT.Auth.Core.Dto.SMS;
using CREDIT.Integration.Core.Enum;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AuthExceptionEnum = CREDIT.Auth.Core.Enum.AuthExceptionEnum;
using Notification_Type = CREDIT.Auth.Core.Enum.Notification_Type;
using Credit.Shared.Enum;

namespace CREDIT.Auth.Application.Admin.AdminServices.Authenticate.Commands.BeginAdminLogin
{
    public class BeginAdminLoginCommandHandler : IRequestHandler<BeginAdminLoginCommand, BeginLoginOutput>
    {
        private readonly CreditAdminUserManager _userManager;
        private readonly ApplicationSignInManager _signInManager; 
        private readonly AuthAppSettingsConfiguration _settings; 
        private readonly IUnitOfWork _unitOfWork;
        //private readonly IAuthEmailNotification _mailSender;
        private readonly IAuthSmsNotification _smsProvider;
        private readonly IAuthUtilities _utilities;  
         
        //private string _deviceName;
        private readonly IMediator _mediator;

        public BeginAdminLoginCommandHandler(
            CreditAdminUserManager userManager,
            ApplicationSignInManager signInManager, 
            IUnitOfWork unitOfWork,
            AuthAppSettingsConfiguration settings,
            IWebHostEnvironment env,
            //IAuthEmailNotification mailSender,
            IAuthUtilities utilities,
            IAuthSmsNotification smsProvider,     
            IMediator mediator)
        {
            this._userManager = userManager;
            this._signInManager = signInManager;
            this._unitOfWork = unitOfWork;
            this._settings = settings;
            //this._mailSender = mailSender;
            this._utilities = utilities;
            this._smsProvider = smsProvider;  
            _mediator = mediator;
        }
        public async Task<BeginLoginOutput> Handle(BeginAdminLoginCommand request, CancellationToken token)
        {
            var output = new BeginLoginOutput();

            var user = await _userManager.GetAdminUserByEmail(request.request.Email.Trim());
            if (user == null)
                throw new AppException(AuthExceptionEnum.UserNotFound);
            
            if (user.UserTypeId != Constants.CreditAdminUser && user.UserTypeId != Constants.FinanceUserDashboard)
                throw new AppException(AuthExceptionEnum.InvalidUserType);

            if (user.IsDeleted)
                throw new AppException(AuthExceptionEnum.UserDeleted);

            if (user.IsBlocked)
            {
                output.IsBlocked = true;
                return output;
            }

            if (!user.PhoneNumberConfirmed)
                throw new AppException(AuthExceptionEnum.UserPhoneNotActiveConfirmed);

            if (!user.EmailConfirmed)
                throw new AppException(AuthExceptionEnum.UserEmailNotconfirmed);


            var result = await _signInManager.PasswordSignInAsync(user, request.request.Password, false, true);
            if (!result.Succeeded)
                throw new AppException(AuthExceptionEnum.UserLoginDataNotCorrect);

            var allActiveSessions = await _unitOfWork.UserSession.GetActiveSessions(token, x => x.UserId == user.Id);
            var currentActiveSession = allActiveSessions.FirstOrDefault();

            string userAgent = _utilities.GetUserAgent();
            //_deviceName = _utilities.GetDeviceName(userAgent);

            string otp = _utilities.GetOtpRandom().ToString();
            var sendSmsRes = await SendOtpSms(user.Email, user.PhoneNumber, otp, SMSMethodEnum.LoginOTP, token);
            if (!sendSmsRes)
                throw new AppException(AuthExceptionEnum.SendSMSFailed);

            if (_settings.Environment.ToLower() == "testing")
            {
                output.OTP = otp;
            }
            output.Status = true;
            return output;
        }
     
        private async Task<bool> SendOtpSms(string email, string mobile, string otp, SMSMethodEnum method, CancellationToken token)
        {
            try
            {
                UserOTP newOtp = UserOTP.CreateAdminUserOTP(
                    method.ToString(), 
                    mobile, 
                    email, 
                    otp, 
                    _settings.Settings.OtpExpiryDateMinutes);

                var smsModel = new AuthSMSRequestDTO
                {
                    PhoneNumber = mobile,                    
                    Method = method.ToString(),
                    Otp = otp,
                    Email = email,
                    SmsTemplate = "SMSLogin"
                };
                var smsOutput = await _smsProvider.SendSmsAsync(smsModel, token);
				Serilog.Log.Information("SMS API Response: {Response}", smsOutput);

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
				Serilog.Log.Error(e, e.ToString());
				throw new AppException(AuthExceptionEnum.SendSMSFailed);
            }
        }
    }
}

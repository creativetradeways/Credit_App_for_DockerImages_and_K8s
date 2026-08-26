using CREDIT.Auth.Core;
using CREDIT.Auth.Core.Dto.SMS;
using CREDIT.Auth.Core.Entities.User;
using CREDIT.Auth.Core.Global;
using CREDIT.Auth.Core.Helpers;
using CREDIT.Auth.Core.UnitOfWork;
using CREDIT.Auth.Infrastructure.Identity;
using CREDIT.Integration.Core.Enum;
using MediatR;
using Microsoft.AspNetCore.Hosting;
using AuthExceptionEnum = CREDIT.Auth.Core.Enum.AuthExceptionEnum;

namespace CREDIT.Auth.Application.Dashboard.Services.UserServices.Commands.ChangePassword
{
    public class BeginChangePasswordCommandHandler : IRequestHandler<BeginChangePasswordCommand, bool>
    {
        private readonly ProviderUserManager _userManager;
        private readonly ApplicationSignInManager _signInManager;
        private readonly AuthAppSettingsConfiguration _settings;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAuthEmailNotification _mailSender;
        private readonly IAuthSmsNotification _smsProvider;
        private readonly IAuthUtilities _utilities;

        //private string _deviceName;
        private readonly IMediator _mediator;

        public BeginChangePasswordCommandHandler(
            ProviderUserManager userManager,
            ApplicationSignInManager signInManager,
            IUnitOfWork unitOfWork,
            AuthAppSettingsConfiguration settings,
            IWebHostEnvironment env,
            IAuthEmailNotification mailSender,
            IAuthUtilities utilities,
            IAuthSmsNotification smsProvider,
            IMediator mediator)
        {
            this._userManager = userManager;
            this._signInManager = signInManager;
            this._unitOfWork = unitOfWork;
            this._settings = settings;
            this._mailSender = mailSender;
            this._utilities = utilities;
            this._smsProvider = smsProvider;
            _mediator = mediator;
        }
        public async Task<bool> Handle(BeginChangePasswordCommand request, CancellationToken token)
        {

            var user = await _userManager.GetProviderUserByEmail(request.request.Email.Trim());
            if (user == null)
                throw new AppException(AuthExceptionEnum.UserNotFound);

            if (user.UserTypeId == Constants.CreditUserType)
                throw new AppException(AuthExceptionEnum.InvalidUserType);

            if (user.IsDeleted)
                throw new AppException(AuthExceptionEnum.UserDeleted);

            if (user.IsBlocked)
            {
                throw new AppException(AuthExceptionEnum.UserBlocked);
            
            }

            if (!user.PhoneNumberConfirmed)
                throw new AppException(AuthExceptionEnum.UserPhoneNotActiveConfirmed);

            if (!user.EmailConfirmed)
                throw new AppException(AuthExceptionEnum.UserEmailNotconfirmed);


            var result = await _signInManager.PasswordSignInAsync(user.UserName, request.request.Password, false, true);
            if (!result.Succeeded)
                throw new AppException(AuthExceptionEnum.UserLoginDataNotCorrect);


            var allActiveSessions = await _unitOfWork.UserSession.GetActiveSessions(token, x => x.UserId == user.Id);
            var currentActiveSession = allActiveSessions.FirstOrDefault();

            string userAgent = _utilities.GetUserAgent();
            //_deviceName = _utilities.GetDeviceName(userAgent);

            string otp = _utilities.GetOtpRandom().ToString();
            var sendSmsRes = await SendOtpSms(
                user.Email,
                user.PhoneNumber,
                otp,
                SMSMethodEnum.LoginOTP,
                user.UserTypeId,
                token);
            if (!sendSmsRes)
                throw new AppException(AuthExceptionEnum.SendSMSFailed);

            //if (_settings.Environment.ToLower() == "testing")
            //{
            //    output.OTP = otp;
            //}
           
            return true;
        }

        private async Task<bool> SendOtpSms(
            string email,
            string mobile,
            string otp,
            SMSMethodEnum method,
            int userTypeId,
            CancellationToken token)
        {
            try
            {
                UserOTP newOtp = UserOTP.CreateDashboardUserOTP(
                    method.ToString(),
                    mobile,
                    email,
                    otp,
                    userTypeId,
                    _settings.Settings.OtpExpiryDateMinutes);

                var smsModel = new AuthSMSRequestDTO
                {
                    PhoneNumber = mobile,
                    Method = method.ToString(),
                    Otp = otp,
                    Email = email,
                    SmsTemplate = "SMSLogin",
                    UserTypeId = userTypeId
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
                Serilog.Log.Error(e.ToString());
                throw new AppException(AuthExceptionEnum.SendSMSFailed);
            }
        }
    }
}

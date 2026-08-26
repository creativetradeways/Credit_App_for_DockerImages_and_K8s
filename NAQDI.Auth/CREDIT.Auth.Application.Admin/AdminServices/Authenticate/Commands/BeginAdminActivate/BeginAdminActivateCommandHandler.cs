using CREDIT.Auth.Core;
using CREDIT.Auth.Core.Dto.Authentication.OutPut;
using CREDIT.Auth.Core.Entities.User;
using CREDIT.Auth.Core.Global;
using CREDIT.Auth.Core.Helpers;
using CREDIT.Auth.Core.UnitOfWork;
using CREDIT.Auth.Infrastructure.Helpers;
using CREDIT.Auth.Infrastructure.Identity;
using CREDIT.Core.Enum;
using CREDIT.Auth.Core.Dto.SMS;
using CREDIT.Integration.Core.Enum;
using MediatR;
using AuthExceptionEnum = CREDIT.Auth.Core.Enum.AuthExceptionEnum;

namespace CREDIT.Auth.Application.Dashboard.Services.UserServices.Commands.BeginActivate
{
    public class BeginAdminActivateCommandHandler : IRequestHandler<BeginAdminActivateCommand, BeginActivateDashboardAccountOutput>
    {
        private readonly ICreditAdminUserManager _userManager;
        private readonly ApplicationUserManager _appUserManager;
        private readonly IAuthEmailNotification _mailSender;
        private readonly IUserPasswordService _userPasswordService;
        private readonly ApplicationSignInManager _signInManager;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAuthUtilities _utilities;
        private readonly IAuthSmsNotification _smsProvider;
        private readonly AuthAppSettingsConfiguration _settings;

        public BeginAdminActivateCommandHandler(
            ICreditAdminUserManager userManager,
            IAuthEmailNotification mailSender,
            IUserPasswordService userPasswordService,
            ApplicationUserManager appUserManager,
            ApplicationSignInManager signInManager,
            IUnitOfWork unitOfWork,
            IAuthUtilities utilities,
            IAuthSmsNotification smsProvider,
            AuthAppSettingsConfiguration settings)
        {
            this._userManager = userManager;
            _mailSender = mailSender;
            _userPasswordService = userPasswordService;
            _appUserManager = appUserManager;
            _signInManager = signInManager;
            _unitOfWork = unitOfWork;
            _utilities = utilities;
            _smsProvider = smsProvider;
            _settings = settings;
        }
        public async Task<BeginActivateDashboardAccountOutput> Handle(BeginAdminActivateCommand request, CancellationToken token)
        {
            var output = new BeginActivateDashboardAccountOutput();
            var existingUser = await _userManager.GetAdminUserByEmail(request.request.Email);

            if (existingUser == null)
                throw new AppException(AuthExceptionEnum.UserNotFound);

            if (existingUser.AdminUserIsActivated != null && existingUser.AdminUserIsActivated.Value)
                throw new AppException(AuthExceptionEnum.UserAlreadyActivated);

            var result = await _signInManager.PasswordSignInAsync(existingUser.Email, request.request.TempPassword, false, true);
            if (!result.Succeeded)
                throw new AppException(AuthExceptionEnum.UserLoginDataNotCorrect);

            string otp = _utilities.GetOtpRandom().ToString();
            var sendSmsRes = await SendOtpSms(
                existingUser.Email,
                existingUser.PhoneNumber,
                otp,
                SMSMethodEnum.LoginOTP,
                existingUser.UserTypeId,
                token);
            if (!sendSmsRes)
            {
                throw new AppException(AuthExceptionEnum.SendSMSFailed);
            }
            if (_settings.Environment.ToLower() == "testing")
            {
                output.OTP = otp;
            }
            output.Success = true;
            return output;
        }

        private async Task<bool> SendOtpSms(
            string email,
            string mobile,
            string otp,
            SMSMethodEnum method,
            int UserTypeId,
            CancellationToken token)
        {
            UserOTP newOtp = UserOTP.CreateDashboardUserOTP(
                method.ToString(),
                mobile,
                email,
                otp,
                UserTypeId,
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
            if (smsOutput.IsSuccessStatusCode)
            {
                await _unitOfWork.UserOTP.AddAsync(newOtp, token);
                await _unitOfWork.CompleteAsync(token);
                return true;
            }
            return false;

        }
    }
}

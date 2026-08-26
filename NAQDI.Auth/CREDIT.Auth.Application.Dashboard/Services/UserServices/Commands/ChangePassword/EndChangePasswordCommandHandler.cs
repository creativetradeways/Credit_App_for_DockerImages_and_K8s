using CREDIT.Auth.Core.Dto.Authentication.Input;
using CREDIT.Auth.Core.Dto.Authentication.OutPut;
using CREDIT.Auth.Core.Global;
using CREDIT.Auth.Core.Helpers;
using CREDIT.Auth.Core.UnitOfWork;
using CREDIT.Auth.Infrastructure.Identity;
using CREDIT.Core.Entities.Users;
using CREDIT.Core.Enum;
using CREDIT.Integration.Core.Enum;
using MediatR;
using AuthExceptionEnum = CREDIT.Auth.Core.Enum.AuthExceptionEnum;

namespace CREDIT.Auth.Application.Dashboard.Services.UserServices.Commands.ChangePassword
{
    public class EndChangePasswordCommandHandler : IRequestHandler<EndChangePasswordCommand, bool>
    {
        private readonly ICreditAdminUserManager _userManager;
        private readonly ApplicationUserManager _appUserManager;
        private readonly IAuthEmailNotification _mailSender;
        private readonly IUserPasswordService _userPasswordService;
        private readonly ApplicationSignInManager _signInManager;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAuthUtilities _utilities;
        private readonly IAuthOtpService _otpService;
        public EndChangePasswordCommandHandler(
            ICreditAdminUserManager userManager,
            IAuthEmailNotification mailSender,
            IUserPasswordService userPasswordService,
            ApplicationUserManager appUserManager,
            ApplicationSignInManager signInManager,
            IUnitOfWork unitOfWork,
            IAuthUtilities utilities,
            IAuthOtpService otpService)
        {
            this._userManager = userManager;
            _mailSender = mailSender;
            _userPasswordService = userPasswordService;
            _appUserManager = appUserManager;
            _signInManager = signInManager;
            _unitOfWork = unitOfWork;
            _utilities = utilities;
            _otpService = otpService;
        }
        public async Task<bool> Handle(EndChangePasswordCommand request, CancellationToken token)
        {
          
            if (request.request.Password == request.request.NewPassword)
                throw new AppException(AuthExceptionEnum.PasswordIdentical);


            var existingUser = await _userManager.GetAdminUserByEmail(request.request.Email);

            if (existingUser == null)
                throw new AppException(AuthExceptionEnum.UserNotFound);

            //var userOtp = await _otpService.VerifyDashboardUserOtp(
            //    SMSMethodEnum.LoginOTP,
            //    existingUser.Email,
            //    request.request.OTP.Trim(),
            //    token);


            if (existingUser.AdminUserIsActivated != null && existingUser.AdminUserIsActivated.Value)
                throw new AppException(AuthExceptionEnum.UserAlreadyActivated);

            var result = await _appUserManager.ChangePasswordAsync(existingUser, request.request.Password, request.request.NewPassword);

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

            existingUser.AdminUserActivationTime = DateTime.UtcNow;
            existingUser.AdminUserIsActivated = true;
            existingUser.PhoneNumberConfirmed = true;
            existingUser.EmailConfirmed = true;

            var addRes = _appUserManager.UpdateAsync(existingUser).Result;
            if (!addRes.Succeeded)
                throw new AppException(AuthExceptionEnum.CreateUserFailed);

            var model = CREDIT.Auth.Core.Dto.Email.Input.AuthSendEmailInputDto.Create(
              Lang: GlobalInfo.lang,
              UserId: existingUser.Id,
              QuotationNo: "",
              CreateionDate: "",
              Status: "",
              Type: CREDIT.Core.Enum.ProductTypeEnum.PersonalLoan.ToString(),
              Provider: "",
              Method: EN_MailMethodsEnum.ConfirmPasswordChange,
              To: existingUser.Email,
              ClientId: existingUser.ClientId,
              ProductTypeId: 0,
              Token: ""
                       
            );
            await _mailSender.SendMailAsync(model, token);

          
            return true;
        }
    }
}

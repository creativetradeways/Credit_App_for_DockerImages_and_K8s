using CREDIT.Auth.Application.Services;
using CREDIT.Auth.Application.Services.Ticket.Queries.SentToUser;
using CREDIT.Auth.Application.Services.UseCases;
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

namespace CREDIT.Auth.Application.Dashboard.Services.UserServices.Commands.EndActivateDashoardUser
{
    public class EndActivateCommandHandler : IRequestHandler<EndActivateCommand, EndActivateDashboardAccountOutput>
    {
        private readonly IProviderUserManager _userManager;
        private readonly ApplicationUserManager _appUserManager;
        private readonly IAuthEmailNotification _mailSender;
        private readonly IUserPasswordService _userPasswordService;
        private readonly ApplicationSignInManager _signInManager;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAuthUtilities _utilities;
        private readonly IAuthOtpService _otpService;
		public EndActivateCommandHandler(
			IProviderUserManager userManager,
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
		public async Task<EndActivateDashboardAccountOutput> Handle(EndActivateCommand request, CancellationToken token)
        {
            var output = new EndActivateDashboardAccountOutput();

            if (request.request.OldPassword == request.request.NewPassword)
                throw new AppException(AuthExceptionEnum.PasswordIdentical);

            if (request.request.NewPassword != request.request.NewConfirmedPassword)
                throw new AppException(AuthExceptionEnum.PasswordMismatch);

            var existingUser = await _userManager.GetProviderUserByEmail(request.request.Email);

            if (existingUser == null)
                throw new AppException(AuthExceptionEnum.UserNotFound);

            var userOtp = await _otpService.VerifyDashboardUserOtp(
                SMSMethodEnum.LoginOTP,
                existingUser.Email, 
                request.request.Otp.Trim(),
                token);


            if (existingUser.ProviderUserIsActivated != null && existingUser.ProviderUserIsActivated.Value)
                throw new AppException(AuthExceptionEnum.UserAlreadyActivated);

			var result = await _appUserManager.ChangePasswordAsync(existingUser, request.request.OldPassword, request.request.NewPassword);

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

            existingUser.ProviderUserActivationTime = DateTime.UtcNow;
            existingUser.ProviderUserIsActivated = true;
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
              Token: ""//,
             // Message: ""
            );
            await _mailSender.SendMailAsync(model, token);

			//var input = CREDIT.Auth.Core.Dto.Email.Input.SendEmailInputDto.Create
			//(
			//  Lang: "En",
			// UserId: existingUser.Id,
			// QuotationNo: "",
			// CreateionDate: "",
			// Status: "",
			// Type: ProductTypeEnum.PersonalLoan.ToString(),
			// Provider: "",
			// Method: EN_MailMethodsEnum.ReactivationEmail,
			// To: existingUser.Email,
			// ClientId: existingUser.ClientId,
			// ProductTypeId: 0,
			// Token: "",
			// Message: ""
			//);
			//var res = await _mailSender.SendMailAsync(input, token);
			//if (!res)
			//    throw new AppException(ExceptionEnum.SendMailFailed);

			output.Success = true;
            return output;
        }
    }
}

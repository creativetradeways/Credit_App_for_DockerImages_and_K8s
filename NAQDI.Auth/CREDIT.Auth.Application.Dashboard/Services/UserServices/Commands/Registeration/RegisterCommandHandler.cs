using CREDIT.Auth.Core.Dto.Authentication.OutPut;
using CREDIT.Auth.Core.Global;
using CREDIT.Auth.Infrastructure.Identity;
using CREDIT.Integration.Core.Dto.Integeration.MobileVerification.InPut;
using MediatR;
using CREDIT.Integration.Core.Enum;
using AuthExceptionEnum = CREDIT.Auth.Core.Enum.AuthExceptionEnum;
using CREDIT.Auth.Application.Services.UseCases;
using CREDIT.Auth.Core.Entities.Identity;
using Microsoft.AspNetCore.Identity;
using CREDIT.Auth.Core;
using CREDIT.Auth.Core.UnitOfWork;
using CREDIT.Auth.Core.Helpers;
using CREDIT.Auth.Core.Enum;

namespace CREDIT.Auth.Application.Dashboard.Services.UserServices.Commands.Registeration
{
	public class RegisterCommandHandler : IRequestHandler<RegisterCommand, BeginDashboardRegisterOutput>
	{
		private readonly IProviderUserManager _userManager;
		private readonly ApplicationUserManager _appUserManager;
		private readonly IAuthEmailNotification _mailSender;
		private readonly IUserPasswordService _userPasswordService;
        private readonly AuthAppSettingsConfiguration _settings;
        private readonly GlobalInfo _globalInfo;
        private readonly IUnitOfWork _unitOfWork;

        public RegisterCommandHandler(
            IProviderUserManager userManager,
            IAuthEmailNotification mailSender,
            IUserPasswordService userPasswordService,
            ApplicationUserManager appUserManager,
            AuthAppSettingsConfiguration settings,
            GlobalInfo globalInfo,
            IUnitOfWork unitOfWork)
        {
            this._userManager = userManager;
            _mailSender = mailSender;
            _userPasswordService = userPasswordService;
            _appUserManager = appUserManager;
            _settings = settings;
            _globalInfo = globalInfo;
            _unitOfWork = unitOfWork;
        }
        public async Task<BeginDashboardRegisterOutput> Handle(RegisterCommand request, CancellationToken token)
		{
			var result = new BeginDashboardRegisterOutput();

            var currentUsers = await _userManager.GetProviderUsers(_globalInfo.ProviderId);//request.request.ProviderId.Value);

            //Commented As per new requirement by business to allow more than 5 users for provider//
            //if (currentUsers.Count() >= _settings.Settings.MaxUsersForProvider)
            //    throw new AppException(AuthExceptionEnum.ProviderUsersReachLimit);

            if (_globalInfo.UserTypeId == Constants.CreditAdminUser)			
				result.Success = await RegisterProviderAdminUser(request, token);
			
			else if (_globalInfo.UserTypeId == Constants.ProviderAdminUser|| _globalInfo.UserTypeId == Constants.ProviderSalesEmployeeUser|| _globalInfo.UserTypeId == Constants.ProviderSalesManagerUser)            
				result.Success = await RegisterProviderUser(request, token);			

			return result;
		}
		
        private async Task<bool> RegisterProviderAdminUser(RegisterCommand request, CancellationToken token)
        {
            if (!request.request.ProviderId.HasValue || request.request.ProviderId.Value < 1)
                throw new AppException(AuthExceptionEnum.ProviderIdIsRequired);

            var repeatedUser = await _userManager.GetProviderUserByEmail(
                request.request.CompanyEmail);

            if (repeatedUser != null && repeatedUser.PhoneNumber == request.request.PhoneNumber)
                throw new AppException(AuthExceptionEnum.PhoneNumberAlreadyExist);

            if (repeatedUser != null && repeatedUser.Email.ToLower() == request.request.CompanyEmail.ToLower())
                throw new AppException(AuthExceptionEnum.EmailAlreadyExist);

            var input = MobileVerificationInPutDTO.Create(id: "id", mobile: request.request.PhoneNumber);

            //generate pass
            var randomPassword = _userPasswordService.GeneratePassword();

            var user = new ApplicationUser<string>();
            user.Name = request.request.Name;
            user.UserName = request.request.CompanyEmail;
            user.Email = request.request.CompanyEmail;
            user.PhoneNumber = request.request.PhoneNumber;

            user.PhoneNumberConfirmed = false;
            user.EmailConfirmed = false;
            //user.LastSuccessLogin = DateTime.UtcNow;
            user.CreateDate = DateTime.Now;
            user.ProviderId = request.request.ProviderId;
            user.UserTypeId = Constants.ProviderAdminUser;
            user.ProviderUserIsActivated = false;

            CreateUser(randomPassword, user);

            await _userPasswordService.AddUserPassword(randomPassword, user.Id, token);
            await _unitOfWork.CompleteAsync(token);

            await SendEmail(request, randomPassword, user, token);

            return true;
        }
        private async Task<bool> RegisterProviderUser(RegisterCommand request, CancellationToken token)
        {
            //Populate ProviderId from logged in user//

            request.request.ProviderId = _globalInfo.ProviderId;

            //Populate ProviderId from logged in user//




            var loggedInUser = await _userManager.GetProviderUserByUserId(_globalInfo.UserId) ?? throw new AppException(AuthExceptionEnum.UserNotLoggedIn);

			if (!loggedInUser.ProviderId.HasValue)
                throw new AppException(AuthExceptionEnum.ProviderIdIsRequired); 

            var repeatedUser = await _userManager.GetProviderUserByEmail(
                request.request.CompanyEmail);

            if (repeatedUser != null && repeatedUser.PhoneNumber == request.request.PhoneNumber)
                throw new AppException(AuthExceptionEnum.PhoneNumberAlreadyExist);

            if (repeatedUser != null && repeatedUser.Email.ToLower() == request.request.CompanyEmail.ToLower())
                throw new AppException(AuthExceptionEnum.EmailAlreadyExist);

            var input = MobileVerificationInPutDTO.Create(id: "id", mobile: request.request.PhoneNumber);

            //generate pass
            var randomPassword = _userPasswordService.GeneratePassword();

            var user = new ApplicationUser<string>();
            user.Name = request.request.Name;
            user.UserName = request.request.CompanyEmail;
            user.Email = request.request.CompanyEmail;
            user.PhoneNumber = request.request.PhoneNumber;

            user.PhoneNumberConfirmed = false;
            user.EmailConfirmed = false;
            user.LastSuccessLogin = DateTime.UtcNow;
            user.PhoneNumberConfirmed = false;
            user.CreateDate = DateTime.Now;
            user.UserTypeId = request.request.UserType;//Constants.ProviderUser;
            user.ProviderUserIsActivated = false;
			user.ProviderId = loggedInUser.ProviderId;
            user.ProductId = request.request.ProductId;
            CreateUser(randomPassword, user);

            await _userPasswordService.AddUserPassword(randomPassword, user.Id, token);
            await _unitOfWork.CompleteAsync(token);

            await SendEmail(request, randomPassword, user, token);
            return true;
        }

        private void CreateUser(string randomPassword, ApplicationUser<string> user)
        {            
            var addRes = _appUserManager.CreateAsync(user, randomPassword).Result;
            if (!addRes.Succeeded)
            {
                ValidatePassword(addRes);

                if (addRes.Errors.First().Code == "DuplicateUserName")
                    throw new AppException(AuthExceptionEnum.UserAlreadyExists);

                throw new AppException(AuthExceptionEnum.CreateUserFailed);
            }
        }
        private static void ValidatePassword(IdentityResult addRes)
        {
            if (addRes.Errors.ToList()[0].Code == "PasswordTooShort")
                throw new AppException(AuthExceptionEnum.PasswordFormatNotValid);

            if (addRes.Errors.ToList()[0].Code == "PasswordRequiresUpper")
                throw new AppException(AuthExceptionEnum.PasswordRequiresUpper);

            if (addRes.Errors.ToList()[0].Code == "PasswordRequiresNonAlphanumeric")
                throw new AppException(AuthExceptionEnum.PasswordRequiresNonAlphanumeric);

            if (addRes.Errors.ToList()[0].Code == "PasswordRequiresDigit")
                throw new AppException(AuthExceptionEnum.PasswordRequiresDigit);
        }
        private async Task SendEmail(RegisterCommand request, string randomPassword, ApplicationUser<string> user, CancellationToken token)
        {
            var model = CREDIT.Auth.Core.Dto.Email.Input.AuthSendEmailInputDto.Create
                            (
                            Lang: GlobalInfo.lang,
                            UserId: user.Id,
                            QuotationNo: "",
                            CreateionDate: DateTime.Now.ToString(),
                            Status: "",
                            Type: "",
                            Provider: "",
                            Method: EN_MailMethodsEnum.EmailMessage,
                            To: request.request.CompanyEmail,
                            ClientId: "",
                            ProductTypeId: 0,
                            Token: "",
                            RandomPassword: randomPassword + "|" + _settings.IdentityUrl.ActivateDashboardUser
                            //Message: $"your password is {randomPassword} \r\n"+
                            //         $"activation link is {_settings.IdentityUrl.ActivateDashboardUser}"
                            );

            var res = await _mailSender.SendMailAsync(model, token);
            if (!res.IsSuccessStatusCode)
                throw new AppException(AuthExceptionEnum.SendMailFailed);
        }


    }
}

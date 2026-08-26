using MediatR;
using Microsoft.AspNetCore.Identity;
using CREDIT.Auth.Application.Services.Ticket.Queries.SentToUser;
using CREDIT.Auth.Core;
using CREDIT.Auth.Core.Dto.Authentication.OutPut;
using CREDIT.Auth.Core.Entities.Identity;
using CREDIT.Auth.Core.Global;
using CREDIT.Auth.Core.Repositories.User;
using CREDIT.Auth.Infrastructure.Identity;
using CREDIT.Core.Enum;
using CREDIT.Auth.Core.UnitOfWork;
using CREDIT.Integration.Core.Enum;
using Newtonsoft.Json;
using System;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using AuthExceptionEnum = CREDIT.Auth.Core.Enum.AuthExceptionEnum;
using CREDIT.Auth.Core.Helpers;
using CREDIT.Integration.Application.Services.Interfaces;
using Credit.Shared.Helpers;
using Credit.Shared.Enum;
namespace CREDIT.Auth.Application.Services.UserService.Commands.EndUpdateUserInfo
{


    public class EndUpdateUserInfoCommandHandler : IRequestHandler<EndUpdateUserInfoCommand, EndUpdateUserInfoOutput>
    {  
        private readonly RoleManager<ApplicationRole<string>> _roleManager;
        private readonly ApplicationUserManager _userManager;
        private readonly IUnitOfWork _unitOfWork;
        private readonly GlobalInfo _globalInfo;
        private readonly IAuthEmailNotification _mailSender;
        private readonly AuthAppSettingsConfiguration _settings;
        private readonly IAuthSmsNotification _smsProvider;
        private readonly IMailCreator _mailCreator;
        private readonly IMediator _mediator;
        private readonly IAuthOtpService _oTpService;
        private readonly IUserPasswordService _userPasswordService; 
        private readonly IYakeenService _YakeenService;
        //private readonly IMobileVerificationService _mobileVerificationService;
        private readonly INafathService _service;
        public EndUpdateUserInfoCommandHandler(ApplicationUserManager userManager
            , RoleManager<ApplicationRole<string>> roleManager
            , IUnitOfWork unitOfWork
            , GlobalInfo globalInfo
            , IPasswordHasher<ApplicationUser<string>> passwordHasher
            , IUserOTPRepository otpRepository
            , IAuthEmailNotification mailSender
            , AuthAppSettingsConfiguration settings
            , IAuthSmsNotification smsProvider
            , IMailCreator mailCreator
           , IMediator mediator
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
            _mediator = mediator;
            this._oTpService = oTpService;
            this._userPasswordService = userPasswordService; 
            _YakeenService = YakeenService;
            //_mobileVerificationService = mobileVerificationService;
            _service = service;
        }

        public async Task<EndUpdateUserInfoOutput> Handle(EndUpdateUserInfoCommand request, CancellationToken token)
        {
            var output = new EndUpdateUserInfoOutput();
            var userInAuth = await _userManager.FindByIdAsync(_globalInfo.UserId);

            var currentPhone = CompletePhoneNumber(request.request?.UserPhone.Trim());
            var newPhone = CompletePhoneNumber(userInAuth.PhoneNumber.Trim());

			var isPhoneChanged = !string.Equals(currentPhone, newPhone, StringComparison.Ordinal);
			var isEmailChanged = !string.Equals(userInAuth.Email, request.request?.UserMail, StringComparison.OrdinalIgnoreCase);

			if (isPhoneChanged && string.IsNullOrWhiteSpace(request.request?.Otp))
				throw new AppException(AuthExceptionEnum.OtpNotFound);

            var phoneNumber = string.IsNullOrEmpty(request.request.UserPhone) ? userInAuth.PhoneNumber : request.request.UserPhone;

			await ValidateUniquenessAsync(request, userInAuth);

            if (isPhoneChanged)
            {
               // await _oTpService.VerifyCreditUserOtp(request.request.SmsMethod.Value, phoneNumber, request.request.Otp, userInAuth.ClientId, token);
				userInAuth.PhoneNumber = request.request.UserPhone;
			}

			if (isEmailChanged)
            {
                var encryptedToken = AESEncryption.Encrypt(JsonConvert.SerializeObject(
                new
                {
                    //UserId = userInAuth.Id,
                    CreatedDate = DateTime.Now,
                    Nin = userInAuth.ClientId,
                    UserEmail = request.request?.UserMail,
                }
                ), _settings.Settings.SecurityManager);

				encryptedToken = HttpUtility.UrlEncode(encryptedToken);
                var model = CREDIT.Auth.Core.Dto.Email.Input.AuthSendEmailInputDto.Create(
                Lang: GlobalInfo.lang,
                 UserId: userInAuth.Id,
                 QuotationNo: "",
                 CreateionDate: "",
                 Status: "",
                 Type: ProductTypeEnum.PersonalLoan.ToString(),
                 Provider: "",
                 Method: EN_MailMethodsEnum.UpdateUserInfo,
                To: userInAuth.Email,
                 ClientId: userInAuth.ClientId,
                 ProductTypeId: request.request.ProductType,
                 Token: encryptedToken//,
               //  Message: ""
                );
                await _mailSender.SendMailAsync(model, token);


                var messageNotification_ar = $"عزيزي {userInAuth.Email}" +
                    $" لقد تم تغيير رقم الجوال الخاص بك في منصة كردت بنجاح في {DateTime.Today.DayOfWeek} {DateTime.Now.Date}";
                var messageNotification_en = $"Dear {userInAuth.Email}   Your mobile for your CREDIT account has been changed successfully on {DateTime.Today.DayOfWeek} {DateTime.Now.Date}.";

                await _mediator.Send(new  SentToUserQuery(messageNotification_ar, messageNotification_en, userInAuth.Id, Notification_Type.ReactivateAccount.GetHashCode(),"",""), token);
                userInAuth.Email = request.request.UserMail;
                userInAuth.UserName = request.request.UserMail;
                userInAuth.EmailConfirmed = false;
            }

            await _unitOfWork.CompleteAsync(token);
            output.Status = true;
            return output;
        }

		private string CompletePhoneNumber(string v)
		{
			if (v.Length == 9)
			{
				return v;
			}
			else
			{
				return v.Substring(3, 9);
			}
		}

		private async Task ValidateUniquenessAsync(EndUpdateUserInfoCommand request, ApplicationUser<string> currentUser)
		{
			if (!string.IsNullOrWhiteSpace(request.request.UserMail))
			{
				var emailExists = await _userManager.GetUserByEmail(request.request.UserMail, Constants.CreditUserType);
				if (emailExists != null && emailExists.Id != currentUser.Id)
					throw new AppException(AuthExceptionEnum.MailRegestiredWithAnotherClient, currentUser.UserName);
			}

			if (!string.IsNullOrWhiteSpace(request.request.UserPhone))
			{
				var phoneExists = await _userManager.GetUserByPhone(request.request.UserPhone, Constants.CreditUserType);
				if (phoneExists != null && phoneExists.Id != currentUser.Id)
					throw new AppException(AuthExceptionEnum.PhoneRegestiredWithAnotherClient, currentUser.UserName);
			}
		}
	}
}

using Credit.Shared.Enum;
using CREDIT.Auth.Application.Services.Devices.Commands;
using CREDIT.Auth.Application.Services.Devices.Queries;
using CREDIT.Auth.Application.Services.Devices.Services;
using CREDIT.Auth.Application.Services.Ticket.Queries.SentToUser;
using CREDIT.Auth.Application.Services.UseCases;
using CREDIT.Auth.Core;
using CREDIT.Auth.Core.Dto.Authentication.Input;
using CREDIT.Auth.Core.Dto.Authentication.OutPut;
using CREDIT.Auth.Core.Dto.SMS;
using CREDIT.Auth.Core.Entities.Identity;
using CREDIT.Auth.Core.Entities.User;
using CREDIT.Auth.Core.Global;
using CREDIT.Auth.Core.Helpers;
using CREDIT.Auth.Core.UnitOfWork;
using CREDIT.Auth.Infrastructure.Identity;
using CREDIT.Auth.Infrastructure.Resources;
using CREDIT.Core.Entities.Users;
using CREDIT.Core.Enum;
using CREDIT.Integration.Application.Services.BlackList.Queries.GetClientStatus;
using CREDIT.Integration.Core.Dto.BlackList;
using CREDIT.Integration.Core.Dto.IDto;
using CREDIT.Integration.Core.Enum;
using MediatR;
using Microsoft.AspNetCore.Hosting;
using System;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AuthExceptionEnum = CREDIT.Auth.Core.Enum.AuthExceptionEnum;
using Notification_Type = CREDIT.Auth.Core.Enum.Notification_Type;

namespace CREDIT.Auth.Application.Services.Login.Queries.BeginLogin
{


    public class BeginLoginQueryHandler : IRequestHandler<BeginLoginQuery, BeginLoginOutput>
    {
        private readonly ApplicationUserManager _userManager;
        private readonly ApplicationSignInManager _signInManager;
        private readonly AuthAppSettingsConfiguration _settings;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAuthEmailNotification _mailSender;
        private readonly IAuthSmsNotification _smsProvider;
        private readonly IAuthUtilities _utilities;
        private readonly IDeviceService _deviceService;
        //private string _deviceName;
        private readonly IMediator _mediator;

        public BeginLoginQueryHandler(ApplicationUserManager userManager,
            ApplicationSignInManager signInManager,
            IUnitOfWork unitOfWork,
            AuthAppSettingsConfiguration settings,
            IWebHostEnvironment env,
            IAuthEmailNotification mailSender,
            IAuthUtilities utilities,
            IAuthSmsNotification smsProvider,
            IMediator mediator,
            IDeviceService deviceService)
        {
            this._userManager = userManager;
            this._signInManager = signInManager;
            this._unitOfWork = unitOfWork;
            this._settings = settings;
            this._mailSender = mailSender;
            this._utilities = utilities;
            this._smsProvider = smsProvider;
            _mediator = mediator;
            _deviceService = deviceService;
        }
        public async Task<BeginLoginOutput> Handle(BeginLoginQuery request, CancellationToken token)
        {
            var output = new BeginLoginOutput();

            var user = await _userManager.GetUserByNin(request.request.ClientId.Trim());
            if (user == null)
                throw new AppException(AuthExceptionEnum.UserNotFound);

            if (user.IsDeleted)
                throw new AppException(AuthExceptionEnum.UserDeleted);

            if (user.IsBlocked)
            {
                output.IsBlocked = true;
                return output;
            }

           //await _userManager.ResetAccessFailedCountAsync(user);
         //   await _userManager.SetLockoutEndDateAsync(user, null);

            // optional but useful in some cases
         //   await _userManager.UpdateSecurityStampAsync(user);


            if (user.UserTypeId != Constants.CreditUserType)
                throw new AppException(AuthExceptionEnum.InvalidUserType);

            if (!user.PhoneNumberConfirmed && user.ClientId != "2130635150" && user.ClientId != "2592431460")
                throw new AppException(AuthExceptionEnum.UserPhoneNotActiveConfirmed);

            if (!user.EmailConfirmed && user.ClientId != "2130635150" && user.ClientId != "2592431460")
            {
                var input = CREDIT.Auth.Core.Dto.Email.Input.AuthSendEmailInputDto.Create
                (
                  Lang: "En",
                 UserId: user.Id,
                 QuotationNo: "",
                 CreateionDate: "",
                 Status: "",
                 Type: ProductTypeEnum.PersonalLoan.ToString(),
                 Provider: "",
                 Method: EN_MailMethodsEnum.ReactivationEmail,
                 To: user.Email,
                 ClientId: user.ClientId,
                 ProductTypeId: request.request.ProductType,
                 Token: ""//,
                          //  Message: ""
                );
                var res = await _mailSender.SendMailAsync(input, token);
                if (!res.IsSuccessStatusCode)
                    throw new AppException(AuthExceptionEnum.SendMailFailed);

            }

            if (user.ClientId != "2130635150" && user.ClientId != "2592431460")
            {

                var clientStatus = await _mediator.Send(new BlackListQuery(request.request.ClientId, GlobalInfo.Channel, GlobalInfo.lang), token);
                if (clientStatus.ErrorCode == BaseOutput<GetClientStatusOutput>.ErrorCodes.Success &&
                    clientStatus.Result.Blocked)
                    throw new AppException(AuthExceptionEnum.UserBlackListed);
            }
            //var userOtp = await _unitOfWork.UserOTP.GetUserOTPByNin(user.ClientId.Trim(), token);
            if (user.LastSuccessLogin == null) // || user.LastSuccessLogin.Value.AddMonths(_settings.Settings.RecactivateEmailPeriod) < DateTime.Now)// if user not active for 3 months
            {
                var input = CREDIT.Auth.Core.Dto.Email.Input.AuthSendEmailInputDto.Create
                          (
                  Lang: GlobalInfo.lang,
                 UserId: user.Id,
                 QuotationNo: "",
                 CreateionDate: "",
                 Status: "",
                 Type: ProductTypeEnum.PersonalLoan.ToString(),
                 Provider: "",
                 Method: EN_MailMethodsEnum.DecactivateEmail,
                 To: user.Email,
                 ClientId: user.ClientId,
                 ProductTypeId: request.request.ProductType,
                 Token: ""//,
                          //  Message: ""
                );
                var res = await _mailSender.SendMailAsync(input, token);
                if (!res.IsSuccessStatusCode)
                    throw new AppException(AuthExceptionEnum.SendMailFailed);

                throw new AppException(AuthExceptionEnum.UserNotActiveFor3Months);
            }

            if (user.LockoutEnd != null)
            {
                var input = CREDIT.Auth.Core.Dto.Email.Input.AuthSendEmailInputDto.Create
                  (
                  Lang: GlobalInfo.lang,
                 UserId: user.Id,
                 QuotationNo: "",
                 CreateionDate: "",
                 Status: "",
                 Type: ProductTypeEnum.PersonalLoan.ToString(),
                 Provider: "",
                 Method: EN_MailMethodsEnum.AccountLockedOut,
                 To: user.Email,
                 ClientId: user.ClientId,
                 ProductTypeId: request.request.ProductType,
                 Token: ""//,
                          //  Message: ""
                );
                var res = await _mailSender.SendMailAsync(input, token);
                if (!res.IsSuccessStatusCode)
                    throw new AppException(AuthExceptionEnum.SendMailFailed);

                throw new AppException(AuthExceptionEnum.UserIsLocked);
            }

            var result = await _signInManager.PasswordSignInAsync(user.Email, request.request.Password, false, true);
            if (result.Succeeded)
            {
                //var allActiveSessions = await _unitOfWork.UserSession.GetActiveSessions(token, x => x.UserId == user.Id);
                //var currentActiveSession = allActiveSessions.FirstOrDefault();

                string userAgent = _utilities.GetUserAgent();
                //_deviceName = _utilities.GetDeviceName(userAgent);

                DeviceDto deviceDto = new DeviceDto
                {
                    Channel = request.request.Channel,
                    DeviceId = request.request.DeviceId,
                    DeviceModel = request.request.DeviceModel,
                    DeviceType = request.request.DeviceType,
                    Firebasetoken = request.request.Firebasetoken,
                    Version = request.request.Version,
                    ProductType = request.request.ProductType
                };
                await _deviceService.ManageUserDevices(deviceDto, user, userAgent, token);
                //Hard coded for Apple employee login to bypass OTP, as per request, to be removed later//
                string otp;
                if (user.ClientId == "2130635150" || user.ClientId == "2592431460")
                    otp = "1111";
                else
                    otp = _utilities.GetOtpRandom().ToString();
                bool sendSmsRes;
                //if (_settings.Environment.ToLower() != "testing")
                //     sendSmsRes = await SendOtpSms(user.ClientId, user.Name ?? user.Email, user.PhoneNumber, otp, SMSMethodEnum.LoginOTP, request.request.ProductType, token);
                //else
                     sendSmsRes = await SendOtpSms(user.ClientId,  user.Email, user.PhoneNumber, otp, SMSMethodEnum.LoginOTP, request.request.ProductType, token);
                if (!sendSmsRes)
                {
                    throw new AppException(AuthExceptionEnum.SendSMSFailed);
                }
                if (_settings.Environment.ToLower() == "testing")
                {
                    output.OTP = otp;
                }
                output.Status = true;
                output.PhoneNumber = user.PhoneNumber;
                return output;
            }

            if (result.IsLockedOut)
            {
                var input = CREDIT.Auth.Core.Dto.Email.Input.AuthSendEmailInputDto.Create(
                  Lang: GlobalInfo.lang,
                 UserId: user.Id,
                 QuotationNo: "",
                 CreateionDate: "",
                 Status: "",
                 Type: ProductTypeEnum.PersonalLoan.ToString(),
                 Provider: "",
                 Method: EN_MailMethodsEnum.AccountLockedOut,
                 To: user.Name??user.Email,
                 ClientId: user.ClientId,
                 ProductTypeId: request.request.ProductType,
                 Token: ""//,
                          //   Message: ""
                );
                var res = await _mailSender.SendMailAsync(input, token);
                if (!res.IsSuccessStatusCode)
                    throw new AppException(AuthExceptionEnum.SendMailFailed);

                throw new AppException(AuthExceptionEnum.UserIsLocked);
            }

            throw new AppException(AuthExceptionEnum.UserLoginDataNotCorrect);
        }


        private async Task<bool> SendOtpSms(string nin, string email, string mobile, string otp, SMSMethodEnum method, int productType, CancellationToken token)
        {
            try
            {
                UserOTP newOtp = UserOTP.CreateCreditUserOTP(method.ToString(), nin, mobile, email, otp, _settings.Settings.OtpExpiryDateMinutes);

                var smsModel = new AuthSMSRequestDTO
                {
                    PhoneNumber = mobile,
                    ReferenceId = nin,
                    Method = method.ToString(),
                    Otp = otp,
                    Email = email,
                    SmsTemplate = "SMSLogin",
                    Module = productType.ToString(),
                    ProductType = productType
                };
                if (nin == "2130635150" || nin == "2592431460")
                    return true;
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
                throw new AppException(AuthExceptionEnum.SendSMSFailed);
            }
        }
    }
}

//using MediatR;
//using Microsoft.AspNetCore.Identity;
//using Microsoft.EntityFrameworkCore.SqlServer.Query.Internal;
//using CREDIT.Auth.Application.Services.BlackList.Queries.GetClientStatus;
//using CREDIT.Auth.Application.Services.Ticket.Queries.SentNafathToUser;
//using CREDIT.Auth.Application.Services.Ticket.Queries.SentToUser;
//using CREDIT.Auth.Core;
//using CREDIT.Auth.Core.Dto.Authentication;
//using CREDIT.Auth.Core.Dto.Authentication.Input;
//using CREDIT.Auth.Core.Dto.Authentication.OutPut;
//using CREDIT.Auth.Core.Dto.Integeration.Email; 
//using CREDIT.Auth.Core.Entities.Identity;
//using CREDIT.Auth.Core.Entities.User;
//using CREDIT.Auth.Core.Enum;
//using CREDIT.Auth.Core.Global;
//using CREDIT.Auth.Core.Helpers;
//using CREDIT.Auth.Core.Repositories.User;
//using CREDIT.Auth.Core.UnitOfWork;
//using CREDIT.Auth.Infrastructure.Helpers;
//using CREDIT.Auth.Infrastructure.Identity;
//using CREDIT.Auth.Infrastructure.Notification;
//using CREDIT.Auth.Infrastructure.Resources;
//using CREDIT.Core.Entities.Users;
//using CREDIT.Core.Enum;
//using CREDIT.Integration.Application.Integration.Services.Integration;
//using CREDIT.Integration.Application.Integration.Services.Integration.Interfaces;
//using CREDIT.Integration.Application.Services.Integration.DTO;
//using CREDIT.Integration.Core.Dto.BlackList;
//using CREDIT.Integration.Core.Dto.IDto;
//using CREDIT.Integration.Core.Dto.Integeration.MobileVerification.InPut;
//using CREDIT.Integration.Core.Dto.Integeration.MobileVerification.OutPut;
//using CREDIT.Integration.Core.Dto.Integeration.Nafath;
//using CREDIT.Integration.Core.Dto.Integeration.Simah.OutPut;
//using CREDIT.Integration.Core.Dto.Integeration.Yakeen;
//using CREDIT.Integration.Core.Dto.Integeration.Yakeen.OutPut;
//using CREDIT.Integration.Core.Dto.Nafath.Input;
//using CREDIT.Integration.Core.Entities.Integeration.Nafath;
//using CREDIT.Integration.Core.Enum;
//using Newtonsoft.Json;
//using Newtonsoft.Json.Linq;
//using System;
//using System.Collections.Generic;
//using System.Diagnostics;
//using System.Linq;
//using System.Reflection;
//using System.Security.Policy;
//using System.Security.Principal;
//using System.Text;
//using System.Threading;
//using System.Threading.Channels;
//using System.Threading.Tasks;
//using System.Web;
//using System.Xml.Linq;
//using static System.Net.WebRequestMethods;
//using AppEnum = CREDIT.Auth.Core.Enum.AppEnum;
//using ExceptionEnum = CREDIT.Auth.Core.Enum.ExceptionEnum;
//using IEmailNotification = CREDIT.Auth.Application.Services.UseCases.IEmailNotification;
//using ISmsNotification = CREDIT.Auth.Application.Services.UseCases.ISmsNotification;
//using Notification_Type = CREDIT.Auth.Core.Enum.Notification_Type;



//namespace CREDIT.Auth.Application.Services.UseCases
//{
//    public class UserService : IUserService
//    {
//        private readonly RoleManager<ApplicationRole<string>> _roleManager;
//        private readonly ApplicationUserManager _userManager;
//        private readonly IUnitOfWork _unitOfWork;
//        private readonly GlobalInfo _globalInfo;
//        private readonly IEmailNotification _mailSender;
//        private readonly AppSettingsConfiguration _settings;
//        private readonly IUtilities _utilities;
//        private readonly ISmsNotification _smsProvider;
//        private readonly IMailCreator _mailCreator; 
//        private readonly IOtpService _oTpService;
//        private readonly IUserPasswordService _userPasswordService; 
//        private readonly IYakeenService _YakeenService;
//        private readonly IMobileVerificationService _mobileVerificationService;
//        private readonly INafathService _service;
//        private readonly IMediator _mediator;
//        public UserService(ApplicationUserManager userManager
//            , RoleManager<ApplicationRole<string>> roleManager
//            , IUnitOfWork unitOfWork
//            , GlobalInfo globalInfo
//            , IPasswordHasher<ApplicationUser<string>> passwordHasher
//            , IUserOTPRepository otpRepository
//            , IEmailNotification mailSender
//            , AppSettingsConfiguration settings
//            , IUtilities utilities
//            , ISmsNotification smsProvider
//            , IMailCreator mailCreator 
//            , IOtpService oTpService 
//            , IYakeenService YakeenService
//            , IUserPasswordService userPasswordService
//            , IMobileVerificationService mobileVerificationService,
//INafathService service,
//Mediator mediator)
//        {
//            this._userManager = userManager;
//            this._roleManager = roleManager;
//            this._unitOfWork = unitOfWork;
//            this._globalInfo = globalInfo;
//            this._mailSender = mailSender;
//            this._settings = settings;
//            this._utilities = utilities;
//            this._smsProvider = smsProvider;
//            this._mailCreator = mailCreator; 
//            this._oTpService = oTpService;
//            this._userPasswordService = userPasswordService; 
//            _YakeenService = YakeenService;
//            _mobileVerificationService = mobileVerificationService;
//            _service = service;
//            _mediator = mediator;
//        }

//        public async Task<BeginRegisterOutput> BeginRegisteration(BeginRegisterInput model, CancellationToken token)
//        {
//            var clientStatus = await _mediator.Send(new GetClientStatusQuery(model.ClientId, GlobalInfo.Channel, GlobalInfo.lang), token);
//            if (clientStatus.ErrorCode == BaseOutput<GetClientStatusOutput>.ErrorCodes.Success)
//            {
//                if (clientStatus.Result.Blocked)
//                {
//                    throw new AppException(ExceptionEnum.UserDeleted);
//                }
//            }

//            var result = new BeginRegisterOutput();
//            if (!model.Disclaimer)
//                throw new AppException(ExceptionEnum.DisclaimerError);

//            var repeatedUser = await _userManager.GetUser(model.Email, model.PhoneNumber, model.ClientId);
//            if (repeatedUser != null && repeatedUser.PhoneNumber == model.PhoneNumber)
//            {
//                throw new AppException(ExceptionEnum.PhoneNumberAlreadyExist);
//            }
//            if (repeatedUser != null && repeatedUser.Email.ToLower() == model.Email.ToLower())
//            {
//                throw new AppException(ExceptionEnum.EmailAlreadyExist);
//            }
//            if (repeatedUser != null && repeatedUser.ClientId == model.ClientId)
//            {
//                throw new AppException(ExceptionEnum.ClientIdAlreadyExist);
//            }

//            var yakeenReqModl = YakeenInfoRequestModel.Create(
//                BirthDate: model.ClientDateOfBirth,
//                ClientId: model.ClientId,
//                Channel: GlobalInfo.Channel,
//                UserId: "",
//                UserName: ""
//            );
//            var yakeenClientOutput = await _YakeenService.SaudiOrNonSaudiByNin(model.ClientId, model.ClientDateOfBirth, token);
//            if (yakeenClientOutput.ErrorCode != BaseOutput<YakeenSaudiOrNonSauidiByNinOutPutDTO>.ErrorCodes.Success)
//                throw new AppException(ExceptionEnum.YakeenClientNotFound);

//            var input = MobileVerificationInPutDTO.Create(id: model.ClientId, mobile: model.PhoneNumber);

//            var verificationRes = await _mobileVerificationService.VerifyMobileNumber(input, token);
//            if (verificationRes.ErrorCode != BaseOutput<MobileVerificationOutPutDTO>.ErrorCodes.Success)
//                throw new AppException(ExceptionEnum.PhoneNumberNotCorrect);

//            string otp = _utilities.GetOtpRandom().ToString();
//            var sendSmsRes = await SendOtpSms(null, model.ClientId, model.Email, model.PhoneNumber, otp, SMSMethodEnum.RegisterOTP, model.ProductType, token);
//            if (!sendSmsRes)
//                throw new AppException(ExceptionEnum.SendSMSFailed);

//            result.Succes = true;
//            result.OTP = otp;
//            return result;
//        }
//        public async Task<EndRegisterOutput> EndRegisteration(EndRegisterInput model, CancellationToken token)
//        {
//            if (!model.Disclaimer)
//                throw new AppException(ExceptionEnum.DisclaimerError);

//            var userOtp = await _oTpService.VerifyOtp(SMSMethodEnum.RegisterOTP, model.PhoneNumber, model.Otp, model.ClientId, token);

//            var user = Mapper.MapperObject.Mapper.Map<ApplicationUser<string>>(model);
//            user.PhoneNumberConfirmed = false;
//            user.EmailConfirmed = false;
//            user.LastSuccessLogin = DateTime.UtcNow;
//            user.PhoneNumberConfirmed = true;
//            user.CreateDate = DateTime.Now;
//            var addRes = _userManager.CreateAsync(user, model.Password).Result;
//            if (!addRes.Succeeded)
//            {
//                if (addRes.Errors.ToList()[0].Code == "PasswordTooShort")
//                    throw new AppException(ExceptionEnum.PasswordFormatNotValid);

//                if (addRes.Errors.ToList()[0].Code == "PasswordRequiresUpper")
//                    throw new AppException(ExceptionEnum.PasswordRequiresUpper);

//                if (addRes.Errors.ToList()[0].Code == "PasswordRequiresNonAlphanumeric")
//                    throw new AppException(ExceptionEnum.PasswordRequiresNonAlphanumeric);

//                if (addRes.Errors.ToList()[0].Code == "PasswordRequiresDigit")
//                    throw new AppException(ExceptionEnum.PasswordRequiresDigit);

//                throw new AppException(ExceptionEnum.RecordUpdateFailed);
//            }
//            await _userPasswordService.AddUserPassword(model.Password, user.Id, token);
//            await _unitOfWork.CompleteAsync(token);

//            var t = AESEncryption.Encrypt(JsonConvert.SerializeObject(
//                        new
//                        {
//                            UserId = user.Id,
//                            CreatedDate = DateTime.Now,
//                            Nin = model.ClientId,
//                            UserEmail = model.Email,
//                        }
//                    ));
//            t = HttpUtility.UrlEncode(t);
//            var input = CREDIT.Auth.Core.Dto.Email.Input.SendEmailInputDto.Create
//                  (
//                  Lang: GlobalInfo.lang,
//                 UserId: user.Id,
//                 QuotationNo: "",
//                 CreateionDate: "",
//                 Status: "",
//                 Type: ProductTypeEnum.PersonalLoan.ToString(),
//                 Provider: "",
//                 Method: EN_MailMethodsEnum.ActivationEmail,
//                 To: user.Email,
//                 ClientId: user.ClientId,
//                 ProductTypeId: model.ProductType,
//                  Token: t,
//                 Message: ""
//                );

//            var res = await _mailSender.SendMailAsync(input, token);
//            if (!res)
//                throw new AppException(ExceptionEnum.SendMailFailed);

//            return new EndRegisterOutput { Succes = true, Key = t };
//        }

//        public async Task<ActivateEmailOutput> ActivateEmail(ActivateEmailInput input, CancellationToken token)
//        {
//            var result = new ActivateEmailOutput();
//            var decryptedKey = JsonConvert.DeserializeObject<EmailModelDto>(AESEncryption.Decrypt(HttpUtility.UrlDecode(input.Key)));

//            if (decryptedKey.CreatedDate.Value.AddHours(_settings.ExpirySettings.ActivateEmailExpiry) < DateTime.Now)
//                throw new AppException(ExceptionEnum.EmailExpired);

//            if (decryptedKey.UserId == null)
//                throw new AppException(ExceptionEnum.UserNotFound);

//            var user = await _userManager.FindByIdAsync(decryptedKey.UserId);
//            if (user == null)
//                throw new AppException(ExceptionEnum.UserNotFound);

//            user.EmailConfirmed = true;
//            user.LastSuccessLogin = DateTime.Now;
//            var res = await _userManager.UpdateAsync(user);
//            if (!res.Succeeded)
//                throw new AppException(ExceptionEnum.RecordUpdateFailed);

//            var messageNotification_en = $"Dear {user.Email} Welcome to NQDI portal, your account was created successfully in NQDI platform on {DateTime.Today.DayOfWeek} {DateTime.Now.Date}";
//            var messageNotification_ar = $"عزيزي {user.Email}" + $" مرحبا بك في منصة كردت، تم إنشاء حسابك بنجاح في منصة كردت في {DateTime.Today.DayOfWeek} {DateTime.Now.Date}";

//            await _mediator.Send(new SentToUserQuery(messageNotification_ar, messageNotification_en, user.Id,
//                Notification_Type.AccountCreation.GetHashCode()), token);
//            result.Success = true;
//            return result;
//        }

//        public async Task<ActivateEmailOutput> ChangeEmail(ActivateEmailInput input, CancellationToken token)
//        {
//            var result = new ActivateEmailOutput();
//            var decryptedKey = JsonConvert.DeserializeObject<EmailModelDto>(AESEncryption.Decrypt(HttpUtility.UrlDecode(input.Key)));

//            if (decryptedKey.CreatedDate.Value.AddHours(_settings.ExpirySettings.ActivateEmailExpiry) < DateTime.Now)
//                throw new AppException(ExceptionEnum.EmailExpired);

//            if (decryptedKey.UserId == null)
//                throw new AppException(ExceptionEnum.UserNotFound);

//            var user = await _userManager.FindByIdAsync(decryptedKey.UserId);
//            if (user == null)
//                throw new AppException(ExceptionEnum.UserNotFound);

//            user.EmailConfirmed = true;

//            var res = await _userManager.UpdateAsync(user);
//            if (!res.Succeeded)
//                throw new AppException(ExceptionEnum.RecordUpdateFailed);

//            var model = CREDIT.Auth.Core.Dto.Email.Input.SendEmailInputDto.Create
//                (
//                  Lang: "En",
//                 UserId: user.Id,
//                 QuotationNo: "",
//                 CreateionDate: "",
//                 Status: "",
//                 Type: ProductTypeEnum.PersonalLoan.ToString(),
//                 Provider: "",
//                 Method: EN_MailMethodsEnum.EmailActivated,
//                 To: user.Email,
//                 ClientId: user.ClientId,
//                 ProductTypeId: input.ProductType,
//                 Token: "",
//                 Message: ""
//                ); 
//            await _mailSender.SendMailAsync(model, token);

//            var smsModel = new SMSRequestDTO
//            {
//                PhoneNumber = user.PhoneNumber,
//                ReferenceId = user.ClientId,
//                Method = string.Empty,
//                Otp = string.Empty,
//                Email = user.Email,
//                SmsTemplate = "SMSEmailActivation",
//                Module = string.Empty,
//                ProductType = input.ProductType
//            };
//            var smsOutput = await _smsProvider.SendSmsAsync(smsModel, token);

//            result.Success = true;
//            return result;
//        }
//        public async Task<ResetPasswordOutput> ResetPassword(ResetPasswordInput input, CancellationToken token)
//        {
//            var output = new ResetPasswordOutput();
//            var user = await _userManager.FindByIdAsync(_globalInfo.UserId);

//            if (user == null)
//                throw new AppException(ExceptionEnum.UserNotFound);

//            if (!await _userManager.CheckPasswordAsync(user, input.OldPassword))
//                throw new AppException(ExceptionEnum.WrongCredentials);

//            string otp = _utilities.GetOtpRandom().ToString();
//            if (!await SendOtpSms(user.Id, user.ClientId, user.Email, user.PhoneNumber, otp, SMSMethodEnum.ResetPassword, input.ProductType, token))
//                throw new AppException(ExceptionEnum.SendSMSFailed);

//            output.Status = true;
//            output.Otp = otp;
//            return output;
//        }
//        public async Task<CompleteResetPasswordOutput> CompleteResetPassword(CompleteResetPasswordInput input, CancellationToken token)
//        {
//            var output = new CompleteResetPasswordOutput();
//            var user = await _userManager.FindByIdAsync(_globalInfo.UserId);
//            if (user == null)
//                throw new AppException(ExceptionEnum.UserNotFound);

//            if (!await _userManager.CheckPasswordAsync(user, input.OldPassword))
//                throw new AppException(ExceptionEnum.WrongCredentials);

//            if (await _userPasswordService.CheckIsOldPassword(input.NewPassword, user.Id, token))
//                throw new AppException(ExceptionEnum.PasswordAlreayUsed);

//            await _oTpService.VerifyOtp(SMSMethodEnum.ResetPassword, user.PhoneNumber, input.OTP, user.ClientId, token);

//            var result = await _userManager.ChangePasswordAsync(user, input.OldPassword, input.NewPassword);
//            if (!result.Succeeded)
//            {
//                if (result.Errors.ToList()[0].Code == "PasswordTooShort")
//                    throw new AppException(ExceptionEnum.PasswordFormatNotValid);

//                if (result.Errors.ToList()[0].Code == "PasswordRequiresUpper")
//                    throw new AppException(ExceptionEnum.PasswordRequiresUpper);

//                if (result.Errors.ToList()[0].Code == "PasswordRequiresNonAlphanumeric")
//                    throw new AppException(ExceptionEnum.PasswordRequiresNonAlphanumeric);

//                if (result.Errors.ToList()[0].Code == "PasswordRequiresDigit")
//                    throw new AppException(ExceptionEnum.PasswordRequiresDigit);

//                throw new AppException(ExceptionEnum.RecordUpdateFailed);
//            }

//            var model =  CREDIT.Auth.Core.Dto.Email.Input.SendEmailInputDto.Create(
//                  Lang: GlobalInfo.lang,
//                 UserId: user.Id,
//                 QuotationNo: "",
//                 CreateionDate: "",
//                 Status: "",
//                 Type: ProductTypeEnum.PersonalLoan.ToString(),
//                 Provider: "",
//                 Method: EN_MailMethodsEnum.ConfirmPasswordChange,
//                 To: user.Email,
//                 ClientId: user.ClientId,
//                 ProductTypeId: input.ProductType,
//                 Token: "",
//                 Message: ""
//                ); 
//            await _mailSender.SendMailAsync(model, token);

//            await _unitOfWork.CompleteAsync(token);
//            output.Status = true;
//            await _unitOfWork.CompleteAsync(token);

//            var messageNotification_ar = $"Dear {user.Email} The password for your NQDI account has been changed successfully on {DateTime.Now}";
//            var messageNotification_en = $"Dear {user.Email} The password for your NQDI account has been changed successfully on {DateTime.Now}";

//            await _mediator.Send(new SentToUserQuery(messageNotification_ar, messageNotification_en, user.Id, Notification_Type.PasswordChanged.GetHashCode()), token);
//            return output;
//        }
//        public async Task<SessionDto> GetUserSession(CancellationToken token)
//        {
//            var user = await _userManager.FindByIdAsync(_globalInfo.UserId);

//            var response = Mapper.MapperObject.Mapper.Map<SessionDto>(user);

//            return response;
//        }
//        private async Task<bool> SendOtpSms(string userId, string nin, string email, string mobile, string otp, SMSMethodEnum method, int productType, CancellationToken token)
//        {
//            try
//            {
//                UserOTP newOtp = UserOTP.CreateUserOTP(method.ToString(), nin, mobile, email, otp, _settings.ExpirySettings.OtpExpiryDateMinutes);

//                string otpMessage = string.Empty;
//                switch (method)
//                {
//                    case SMSMethodEnum.RegisterOTP:
//                        otpMessage = "SMSVerifyOtpRegister";
//                        break;
//                    case SMSMethodEnum.ResetPassword:
//                    case SMSMethodEnum.ForgetPassword:
//                        otpMessage = "SMSForgetResetPassword";
//                        break;
//                    case SMSMethodEnum.LoginOTP:
//                        otpMessage = "SMSLogin";
//                        break;
//                }
//                var smsModel = new SMSRequestDTO
//                {
//                    PhoneNumber = mobile,
//                    ReferenceId = nin,
//                    Otp = otp,
//                    Email = email,
//                    Method = method.ToString(),
//                    Module = AppEnum.HomeLoan.ToString(),
//                    SmsTemplate = otpMessage,
//                    ProductType = productType,

//                };
//                var smsOutput = await _smsProvider.SendSmsAsync(smsModel, token);
//                if (smsOutput)
//                {
//                    await _unitOfWork.UserOTP.AddAsync(newOtp, token);
//                    await _unitOfWork.CompleteAsync(token);
//                    return true;
//                }
//                return false;
//            }
//            catch (Exception e)
//            {
//                throw new AppException(ExceptionEnum.SendSMSFailed);
//            }
//        }
//        public async Task<ResendOTPOutput> ResendOtp(ResendOtpInPut input, CancellationToken token)
//        {
//            var output = new ResendOTPOutput();
//            string otp = default(string);
//            if (input.Method == SMSMethodEnum.RegisterOTP)
//            {
//                if (!await _oTpService.CanGetOtp(input.ClientId, input.PhoneNumber, token))
//                    throw new AppException(ExceptionEnum.OTPAfterOneMinute);

//                otp = _utilities.GetOtpRandom().ToString();
//                if (!await SendOtpSms(null, null, null, input.PhoneNumber, otp, input.Method, input.ProductType, token))
//                    throw new AppException(ExceptionEnum.SendSMSFailed);
//            }
//            else
//            {
//                var user = await _userManager.GetUserByNin(input.ClientId);

//                if (user == null)
//                    throw new AppException(ExceptionEnum.UserNotFound);
//                if (!await _oTpService.CanGetOtp(input.ClientId, user.PhoneNumber, token))
//                    throw new AppException(ExceptionEnum.OTPAfterOneMinute);


//                var model =  CREDIT.Auth.Core.Dto.Email.Input.SendEmailInputDto.Create(
//                  Lang: GlobalInfo.lang,
//                 UserId: user.Id,
//                 QuotationNo: "",
//                 CreateionDate: "",
//                 Status: "",
//                 Type: ProductTypeEnum.PersonalLoan.ToString(),
//                 Provider: "",
//                 Method: EN_MailMethodsEnum.ResendOTP,
//                 To: user.Email,
//                 ClientId: user.ClientId,
//                 ProductTypeId: input.ProductType,
//                 Token: "",
//                 Message: ""
//                );
                 
//                await _mailSender.SendMailAsync(model, token);

//                otp = _utilities.GetOtpRandom().ToString();
//                if (!await SendOtpSms(user.Id, user.ClientId, user.Email, user.PhoneNumber, otp, input.Method, input.ProductType, token))
//                    throw new AppException(ExceptionEnum.SendSMSFailed);
//            }
//            output.OTP = otp;
//            output.Succes = true;
//            return output;
//        }
//        public async Task<ResendActivateEmailOutput> ResendActivationEmail(ResendActivateEmailInput input, CancellationToken token)
//        {
//            var result = new ResendActivateEmailOutput();
//            var user = await _userManager.GetUserByNin(input.ClientId);
//            if (user == null)
//            {
//                throw new AppException(ExceptionEnum.UserNotFound);
//            }

//            var key = AESEncryption.Encrypt(JsonConvert.SerializeObject(
//                        new
//                        {
//                            UserId = user.Id,
//                            CreatedDate = DateTime.Now,
//                            ClientId = user.ClientId,
//                            UserEmail = user.Email,
//                        }
//                    ));
//            key = HttpUtility.UrlEncode(key);

//            var model =  CREDIT.Auth.Core.Dto.Email.Input.SendEmailInputDto.Create(
//                  Lang: GlobalInfo.lang,
//                 UserId: user.Id,
//                 QuotationNo: "",
//                 CreateionDate: "",
//                 Status: "",
//                 Type: ProductTypeEnum.PersonalLoan.ToString(),
//                 Provider: "",
//                 Method: EN_MailMethodsEnum.ActivationEmail,
//                 To: user.Email,
//                 ClientId: user.ClientId,
//                 ProductTypeId: input.ProductType,
//                 Token:key,
//                 Message: ""
//                );            
//            await _mailSender.SendMailAsync(model, token);

//            var messageNotification_ar = $"عزيزي {user.UserName}  لقد إستلمت بريد إلكتروني لتفعيل حسابك في منصة كردت.";
//            var messageNotification_en = $"Dear {user.UserName} you received email through this email {user.Email} to reactivate your account";

//            await _mediator.Send(new SentToUserQuery(messageNotification_ar, messageNotification_en, user.Id, Notification_Type.ReactivateAccount.GetHashCode()), token);
//            result.Success = true;
//            result.Key = key;
//            return result;
//        }
//        public async Task<ForgetPasswordOutput> ForgetPassword(ForgetPasswordInput input, CancellationToken token)
//        {
//            var output = new ForgetPasswordOutput();
//            var user = await _userManager.FindByEmailAsync(input.Email);
//            if (user == null)
//            {
//                throw new AppException(ExceptionEnum.UserNotFound);
//            }
//            var key = AESEncryption.Encrypt(JsonConvert.SerializeObject(
//                      new
//                      {
//                          UserId = user.Id,
//                          CreatedDate = DateTime.Now,
//                          ClientId = user.ClientId,
//                          UserEmail = user.Email,
//                      }
//                  ));
//            key = HttpUtility.UrlEncode(key);
//            var model = CREDIT.Auth.Core.Dto.Email.Input.SendEmailInputDto.Create(
//                  Lang: GlobalInfo.lang,
//                 UserId: user.Id,
//                 QuotationNo: "",
//                 CreateionDate: "",
//                 Status: "",
//                 Type: ProductTypeEnum.PersonalLoan.ToString(),
//                 Provider: "",
//                 Method: EN_MailMethodsEnum.ForgetPassword,
//                 To: user.Email,
//                 ClientId: user.ClientId,
//                 ProductTypeId: input.ProductType,
//                 Token: key,
//                 Message: ""
//                );
            
//            await _mailSender.SendMailAsync(model, token);



//            string otp = _utilities.GetOtpRandom().ToString();
//            if (!await SendOtpSms(user.Id, user.ClientId, user.Email, user.PhoneNumber, otp, SMSMethodEnum.ForgetPassword, input.ProductType, token))
//                throw new AppException(ExceptionEnum.SendSMSFailed);

//            output.Success = true;
//            output.Otp = otp;
//            output.Key = key;
//            return output;
//        }
//        public async Task<BaseOutput<bool>> IsExpiredForgetPasswordLink(string key, CancellationToken t)
//        {
//            var output = new BaseOutput<bool>();
//            var token = !string.IsNullOrEmpty(key) ? HttpUtility.UrlDecode(key) : null;

//            var decryptedKey = token != null ? AESEncryption.Decrypt(token) : null;
//            if (decryptedKey == null)
//            {
//                throw new AppException(ExceptionEnum.KeyNotValid);
//            }
//            var result = JsonConvert.DeserializeObject<EmailModelDto>(decryptedKey);

//            if (DateTime.Now > result.CreatedDate.Value.AddHours(_settings.ExpirySettings.ForgetpasswordEmailExpiry))
//                throw new AppException(ExceptionEnum.EmailExpired);

//            output.ErrorCode = BaseOutput<bool>.ErrorCodes.Success;
//            output.Result = true;
//            return output;
//        }
//        public async Task<CompleteForgetPasswordOutput> CompleteForgetPassword(CompleteForgetPasswordInput input, CancellationToken token)
//        {
//            var output = new CompleteForgetPasswordOutput();
//            var key = !string.IsNullOrEmpty(input.Key) ? HttpUtility.UrlDecode(input.Key) : null;

//            var decryptedKey = key != null ? AESEncryption.Decrypt(key) : null;
//            if (decryptedKey == null)
//            {
//                throw new AppException(ExceptionEnum.KeyNotValid);
//            }
//            var result = JsonConvert.DeserializeObject<EmailModelDto>(decryptedKey);
//            if (DateTime.Now > result.CreatedDate.Value.AddHours(_settings.ExpirySettings.ForgetpasswordEmailExpiry))
//                throw new AppException(ExceptionEnum.EmailExpired);

//            var user = await _userManager.FindByIdAsync(result.UserId);
//            if (user == null)
//                throw new AppException(ExceptionEnum.UserNotFound);

//            if (await _userPasswordService.CheckIsOldPassword(input.ConfirmPassword, user.Id, token))
//                throw new AppException(ExceptionEnum.PasswordAlreayUsed);

//            await _oTpService.VerifyOtp(SMSMethodEnum.ForgetPassword, user.PhoneNumber, input.OTP, user.ClientId, token);

//            string code = _userManager.GeneratePasswordResetTokenAsync(user).Result;
//            var res = _userManager.ResetPasswordAsync(user, code, input.Password).Result;
//            if (!res.Succeeded)
//            {
//                if (res.Errors.ToList()[0].Code == "PasswordTooShort")
//                    throw new AppException(ExceptionEnum.PasswordFormatNotValid);

//                if (res.Errors.ToList()[0].Code == "PasswordRequiresUpper")
//                    throw new AppException(ExceptionEnum.PasswordRequiresUpper);

//                if (res.Errors.ToList()[0].Code == "PasswordRequiresNonAlphanumeric")
//                    throw new AppException(ExceptionEnum.PasswordRequiresNonAlphanumeric);

//                if (res.Errors.ToList()[0].Code == "PasswordRequiresDigit")
//                    throw new AppException(ExceptionEnum.PasswordRequiresDigit);
//                throw new AppException(ExceptionEnum.RecordUpdateFailed);
//            }

//            user.LockoutEnd = null;
//            await _userManager.UpdateAsync(user);

//            var model =   CREDIT.Auth.Core.Dto.Email.Input.SendEmailInputDto.Create(
//                  Lang: GlobalInfo.lang,
//                 UserId: user.Id,
//                 QuotationNo: "",
//                 CreateionDate: "",
//                 Status: "",
//                 Type: ProductTypeEnum.PersonalLoan.ToString(),
//                 Provider: "",
//                 Method: EN_MailMethodsEnum.ConfirmPasswordChange,
//                 To: user.Email,
//                 ClientId: user.ClientId,
//                 ProductTypeId: input.ProductType,
//                 Token: "",
//                 Message: ""
//                );
            
//            await _mailSender.SendMailAsync(model, token);


//            output.Success = true;
//            var messageNotification_ar = $"عزيزي {user.Email}" +
//                $"لقد تم تغيير كلمة السر الخاصة بك في منصة كردت بنجاح في {DateTime.Today.DayOfWeek} {DateTime.Now.Date} ";

//            var messageNotification_en = $"Dear {user.Email} The password for your NQDI account has been changed successfully on {DateTime.Today.DayOfWeek} {DateTime.Now.Date}";

//            await _mediator.Send(new  SentToUserQuery(messageNotification_ar, messageNotification_en, user.Id, Notification_Type.PasswordChanged.GetHashCode()), token);
//            await _unitOfWork.CompleteAsync(token);
//            return output;
//        }

//        public async Task<BeginUpdateUserInfoOutput> BeginUpdateUserInfo(BeginUpdateUserInfoInput input, CancellationToken token)
//        {
//            BeginUpdateUserInfoOutput infoOutput = new BeginUpdateUserInfoOutput();

//            var authuser = await _userManager.GetUserByIdAsync(_globalInfo.UserId);
//            if (!authuser.EmailConfirmed)
//                throw new AppException(Core.Enum.ExceptionEnum.UserEmailNotconfirmed);

//            BaseOutput<MobileVerificationOutPutDTO> verifyMobileResponse = null;
//            var phone1 = CompletePhoneNumber(input?.UserPhone.Trim());
//            var phone2 = CompletePhoneNumber(authuser.PhoneNumber.Trim());

//            if (input?.UserPhone != null && (phone1 != phone2))
//            {
//                verifyMobileResponse = await _mobileVerificationService.VerifyMobileNumber(MobileVerificationInPutDTO.Create(id: authuser.ClientId, mobile: input.UserPhone), token);

//                if (!verifyMobileResponse.Result.isOwner)
//                    throw new AppException(ExceptionEnum.PhoneRegestiredWithAnotherClient, authuser.UserName);

//            }

//            var repeatedUser = await _userManager.GetUser(input.UserMail, input.UserPhone, null);
//            if (repeatedUser != null && repeatedUser.Id != _globalInfo.UserId && repeatedUser.PhoneNumber == input.UserPhone)
//                throw new AppException(ExceptionEnum.PhoneRegestiredWithAnotherClient, authuser.ClientId);

//            if (repeatedUser != null && repeatedUser.Id != _globalInfo.UserId && repeatedUser.Email.ToLower() == input?.UserMail?.ToLower())
//                throw new AppException(ExceptionEnum.MailRegestiredWithAnotherClient, authuser.UserName);

//            string otp = _utilities.GetOtpRandom().ToString();
//            var mail = (input?.UserMail is null) ? authuser.Email : input.UserMail;
//            var phone = (input?.UserPhone is null) ? authuser.PhoneNumber : input.UserPhone;

//            if (phone1 != phone2
//                && !await SendOtpSms(authuser.Id, authuser.ClientId, mail, phone, otp, SMSMethodEnum.UpdateUserInfo, input.ProductType, token))
//                throw new AppException(Core.Enum.ExceptionEnum.SendSMSFailed);

//            infoOutput.Otp = otp;
//            infoOutput.Status = true;
//            return infoOutput;
//        }

//        private string CompletePhoneNumber(string v)
//        {
//            if (v.Length == 9)
//            {
//                return v;
//            }
//            else
//            {
//                return v.Substring(3, 9);
//            }
//        }

//        public async Task<EndUpdateUserInfoOutput> EndUpdateUserInfo(EndUpdateUserInfoInput input, CancellationToken token)
//        {
//            var output = new EndUpdateUserInfoOutput();
//            var userInAuth = await _userManager.FindByIdAsync(_globalInfo.UserId);

//            var currentPhone = CompletePhoneNumber(input?.UserPhone.Trim());
//            var newPhone = CompletePhoneNumber(userInAuth.PhoneNumber.Trim());

//            if (currentPhone != newPhone
//                && input?.Otp is null)
//                throw new AppException(ExceptionEnum.OtpNotFound);

//            var phoneNumber = string.IsNullOrEmpty(input.UserPhone) ? userInAuth.PhoneNumber : input.UserPhone;

//            var repeatedUserByMail = await _userManager.GetUserByEmail(input.UserMail);
//            if (repeatedUserByMail != null && repeatedUserByMail.Id != _globalInfo.UserId && repeatedUserByMail.Email.ToLower() == input?.UserMail?.ToLower())
//                throw new AppException(ExceptionEnum.MailRegestiredWithAnotherClient, userInAuth.UserName);

//            var repeatedUserByPhone = await _userManager.GetUserByPhone(input.UserPhone);
//            if (repeatedUserByPhone != null && repeatedUserByPhone.Id != _globalInfo.UserId && repeatedUserByPhone.PhoneNumber == input?.UserPhone)
//                throw new AppException(ExceptionEnum.PhoneRegestiredWithAnotherClient, userInAuth.UserName);

//            if (currentPhone != newPhone)
//                await _oTpService.VerifyOtp(input.SmsMethod.Value, phoneNumber, input.Otp, userInAuth.ClientId, token);

//            if (input?.UserMail != null)
//            {
//                var t = AESEncryption.Encrypt(JsonConvert.SerializeObject(
//                new
//                {
//                    UserId = userInAuth.Id,
//                    CreatedDate = DateTime.Now,
//                    Nin = userInAuth.ClientId,
//                    UserEmail = input?.UserMail,
//                }
//                ));
//                t = HttpUtility.UrlEncode(t);
//                var model =   CREDIT.Auth.Core.Dto.Email.Input.SendEmailInputDto.Create(
//                Lang: GlobalInfo.lang,
//                 UserId: userInAuth.Id,
//                 QuotationNo: "",
//                 CreateionDate: "",
//                 Status: "",
//                 Type: ProductTypeEnum.PersonalLoan.ToString(),
//                 Provider: "",
//                 Method: EN_MailMethodsEnum.UpdateUserInfo,
//                To: userInAuth.Email,
//                 ClientId: userInAuth.ClientId,
//                 ProductTypeId: input.ProductType,
//                 Token: t,
//                 Message: ""
//                ); 
//                await _mailSender.SendMailAsync(model, token);


//                var messageNotification_ar = $"عزيزي {userInAuth.Email}" +
//                    $" لقد تم تغيير رقم الجوال الخاص بك في منصة كردت بنجاح في {DateTime.Today.DayOfWeek} {DateTime.Now.Date}";
//                var messageNotification_en = $"Dear {userInAuth.Email}   Your mobile for your NQDI account has been changed successfully on {DateTime.Today.DayOfWeek} {DateTime.Now.Date}.";

//                await _mediator.Send(new SentToUserQuery(messageNotification_ar, messageNotification_en, userInAuth.Id, Notification_Type.ReactivateAccount.GetHashCode()), token);
//                userInAuth.Email = input.UserMail;
//                userInAuth.UserName = input.UserMail;
//                userInAuth.EmailConfirmed = false;
//            }

//            if (input?.UserPhone != null)
//            {
//                userInAuth.PhoneNumber = input.UserPhone;
//            }
//            await _unitOfWork.CompleteAsync(token);
//            output.Status = true;
//            return output;
//        }

//        public async Task<DeteleAccountOutput> StartDeleteAccount(DeleteAccountInput input, CancellationToken token)
//        {
//            DeteleAccountOutput infoOutput = new DeteleAccountOutput();

//            var authuser = await _userManager.GetUserByIdAsync(_globalInfo.UserId);
//            if (authuser == null)
//                throw new AppException(Core.Enum.ExceptionEnum.UserNotFound);


//            string otp = _utilities.GetOtpRandom().ToString();
//            if (!await SendOtpSms(authuser.Id, authuser.ClientId, authuser.Email, authuser.PhoneNumber,
//                otp, SMSMethodEnum.DeleteAccount, input.ProductType, token))
//                throw new AppException(Core.Enum.ExceptionEnum.SendSMSFailed);

//            return DeteleAccountOutput.Create(Status: true, OTP: otp);
//        }

//        public async Task<CompleteDeleteAccountOutput> CompleteDeleteAccount(CompleteDeleteAccountInput input, CancellationToken token)
//        {
//            var output = new CompleteDeleteAccountOutput();
//            var userInAuth = await _userManager.FindByIdAsync(_globalInfo.UserId);

//            if (input?.OTP is null)
//                throw new AppException(Core.Enum.ExceptionEnum.OtpNotFound);
//            await _oTpService.VerifyOtp(input.SmsMethod.Value, userInAuth.PhoneNumber, input.OTP, userInAuth.ClientId, token);
//            userInAuth.PartialyDeleted = true;
//            userInAuth.PartialyDeleteDate = DateTime.Now;
//            await _unitOfWork.CompleteAsync(token);

//            var messageNotification_ar = $"Dear {userInAuth.Email} you received email Deleteing your account";
//            var messageNotification_en = $"Dear {userInAuth.Email} you received email Deleteing your account";

//            await _mediator.Send(new SentToUserQuery(messageNotification_ar, messageNotification_en, userInAuth.Id, Notification_Type.DeleteAccount.GetHashCode()), token);

//            output.Status = true;
//            return output;
//        }

//        public async Task<GenerateForgetPasswordUserOtpOutPut> GenerateForgetPasswordUserOtp(GenerateForgetPasswordUserOtpInPut input, CancellationToken token)
//        {
//            var key = !string.IsNullOrEmpty(input.Key) ? HttpUtility.UrlDecode(input.Key) : null;
//            var decryptedKey = key != null ? AESEncryption.Decrypt(key) : null;
//            if (decryptedKey == null)
//            {
//                throw new AppException(ExceptionEnum.KeyNotValid);
//            }
//            var result = JsonConvert.DeserializeObject<EmailModelDto>(decryptedKey);
//            if (DateTime.Now > result.CreatedDate.Value.AddHours(_settings.ExpirySettings.ForgetpasswordEmailExpiry))
//                throw new AppException(ExceptionEnum.EmailExpired);

//            var user = await _userManager.FindByIdAsync(result.UserId);
//            if (user == null)
//                throw new AppException(ExceptionEnum.UserNotFound);

//            string otp = _utilities.GetOtpRandom().ToString();
//            if (!await SendOtpSms(user.Id, user.ClientId, user.Email, user.PhoneNumber, otp, SMSMethodEnum.ForgetPassword, input.ProductType, token))
//                throw new AppException(ExceptionEnum.SendSMSFailed);

//            return GenerateForgetPasswordUserOtpOutPut.Create(OTP: otp, Status: true);
//        }

//        public async Task<BaseOutput<bool>> CheckUserPassword(string password, CancellationToken token)
//        {
//            BaseOutput<bool> output = new BaseOutput<bool>();
//            var user = await _userManager.FindByIdAsync(_globalInfo.UserId);
//            var res = await _userManager.CheckPasswordAsync(user, password);
//            output.Result = res;
//            if (res)
//            {
//                output.ErrorCode = BaseOutput<bool>.ErrorCodes.Success;
//                output.ErrorDescription = "Sucess";
//            }
//            else
//            {
//                output.ErrorDescription = "Not Matched Password";
//                output.ErrorCode = BaseOutput<bool>.ErrorCodes.Failed;
//            }
//            return output;
//        }


//        public async Task<GetUserInfoOutput> GetUserInfo(CancellationToken token)
//        {
//            var user = await _userManager.GetUserByIdAsync(_globalInfo.UserId);
//            if (user == null)
//                throw new AppException(ExceptionEnum.UserNotFound);


//            var yakeenClient = await _YakeenService.GetYakeenClient(user.ClientId, token);
//            GetUserInfoOutput getUserInfo = GetUserInfoOutput.Create
//             (
//                UserMail: user.Email,
//                UserName: yakeenClient is null ? string.Empty : yakeenClient?.FirstNameT + " " + yakeenClient?.FatherNameT,
//                UserPhone: user?.PhoneNumber?.Substring(4, 8),
//                EmailConfirmed: user.EmailConfirmed
//            );
//            return getUserInfo;
//        }

//        public async Task<bool> BlockUser(string userid, int productType, CancellationToken token)
//        {
//            var user = await _userManager.FindByIdAsync(userid);
//            if (user == null)
//                throw new AppException(ExceptionEnum.UserNotFound);
//            user.IsBlocked = true;
//            user.BlockDate = DateTime.Now;
//            var updateRes = await _userManager.UpdateAsync(user);
//            if (!updateRes.Succeeded)
//                throw new AppException(ExceptionEnum.RecordUpdateFailed);

//            var model =   CREDIT.Auth.Core.Dto.Email.Input.SendEmailInputDto.Create(
//                Lang: GlobalInfo.lang,
//                 UserId: user.Id,
//                 QuotationNo: "",
//                 CreateionDate: "",
//                 Status: "",
//                 Type: ProductTypeEnum.PersonalLoan.ToString(),
//                 Provider: "",
//                 Method: EN_MailMethodsEnum.BlockAccount,
//                To: user.Email,
//                 ClientId: user.ClientId,
//                 ProductTypeId: productType,
//                 Token: "",
//                 Message: ""
//                );             
//            await _mailSender.SendMailAsync(model, token);


//            var smsModel = new SMSRequestDTO
//            {
//                PhoneNumber = user.PhoneNumber,
//                ReferenceId = user.ClientId,
//                Method = string.Empty,
//                Otp = string.Empty,
//                Email = user.Email,
//                SmsTemplate = "SMSBlockAccount",
//                Module = string.Empty,
//                ProductType = productType
//            };
//            var smsOutput = await _smsProvider.SendSmsAsync(smsModel, token);
//            return smsOutput;
//        }

//        public async Task<VerifyOTPOutput> VerifyOtp(VerifyOtpInPut input, CancellationToken token)
//        {
//            var userOtp = await _unitOfWork.UserOTP.VerifyUserOtp(input.Method.ToString(), input.ClientId, input.Otp, token);

//            if (userOtp == null)
//                return new VerifyOTPOutput { Succes = false };

//            return new VerifyOTPOutput { Succes = true };
//        }

//        public async Task GetPendingStatus(CancellationToken token)
//        {
//            var output = _service.GetPendingStatus(token);
//            foreach (var item in output)
//            {
//                if (item.ErrorCode == BaseOutput<RetriveRequestStatusResponseModel>.ErrorCodes.Success)
//                {

//                    await _mediator.Send(new  SentNafathToUserQuery(item.Result.Status.ToString(), item.Result.UserId), token);
//                }
//            }

//        }
//    }
//}

using Credit.Shared.Enum;
using CREDIT.Auth.Core;
using CREDIT.Auth.Core.Dto.Authentication.OutPut;
using CREDIT.Auth.Core.Dto.SMS;
using CREDIT.Auth.Core.Entities.User;
using CREDIT.Auth.Core.Global;
using CREDIT.Auth.Core.Helpers;
using CREDIT.Auth.Core.UnitOfWork;
using CREDIT.Auth.Infrastructure.Identity;
using CREDIT.Core.Entities.Users;
using CREDIT.Core.Resources;
using CREDIT.Integration.Application.Services.BlackList.Queries.GetClientStatus;
using CREDIT.Integration.Application.Services.Interfaces;
using CREDIT.Integration.Application.Services.Yakeen;
using CREDIT.Integration.Core.Dto.BlackList;
using CREDIT.Integration.Core.Dto.IDto;
using CREDIT.Integration.Core.Dto.Integeration.MobileVerification.InPut;
using CREDIT.Integration.Core.Dto.Integeration.MobileVerification.OutPut;
using CREDIT.Integration.Core.Dto.Integeration.Yakeen;
using CREDIT.Integration.Core.Dto.Integeration.Yakeen.OutPut;
using CREDIT.Integration.Core.Enum;
using MediatR;
using Nest;
using System;
using System.Threading;
using System.Threading.Tasks;
using AppEnum = CREDIT.Auth.Core.Enum.AppEnum;
using AuthExceptionEnum = CREDIT.Auth.Core.Enum.AuthExceptionEnum;

namespace CREDIT.Auth.Application.Services.Register.Queries.BeginRegisteration
{
    public class BeginRegisterQueryHandler : IRequestHandler<BeginRegisterQuery, BeginRegisterOutput>
    {
        private readonly IApplicationUserManager _userManager;
        private readonly IUnitOfWork _unitOfWork; 
        private readonly AuthAppSettingsConfiguration _settings;
        private readonly IAuthSmsNotification _smsProvider;
        private readonly IYakeenService _YakeenService;
        private readonly IMobileVerificationService _mobileVerificationService; 
        private readonly IAuthUtilities _utilities;
        private readonly IMediator _mediator;
        private readonly GlobalInfo _globalInfo;
        public BeginRegisterQueryHandler(
              IApplicationUserManager userManager
            , IUnitOfWork unitOfWork 
            , AuthAppSettingsConfiguration settings
            , IAuthSmsNotification smsProvider
            , IYakeenService YakeenService
            , IMobileVerificationService mobileVerificationService
            , IAuthUtilities utilities
            , IMediator mediator
            , GlobalInfo  globalInfo
          )
        {
            _userManager = userManager;
            _unitOfWork = unitOfWork; 
            _settings = settings;
            _smsProvider = smsProvider;
            _YakeenService = YakeenService;
            _mobileVerificationService = mobileVerificationService;
            _utilities = utilities;
            _mediator = mediator;
            _globalInfo= globalInfo;
            }

        public async Task<BeginRegisterOutput> Handle(BeginRegisterQuery request, CancellationToken token)
        {
            var result = new BeginRegisterOutput();
            if (!request.request.Disclaimer)
                throw new AppException(AuthExceptionEnum.DisclaimerError);

            var repeatedUser = await _userManager.GetUser(request.request.Email, request.request.PhoneNumber, request.request.ClientId, Constants.CreditUserType);
            if (repeatedUser != null && !repeatedUser.IsDeleted)
                throw new AppException(AuthExceptionEnum.UserAlreadyExists);

            var yakeenClientOutput = await _YakeenService.SaudiOrNonSaudiByNin(request.request.ClientId, request.request.ClientDateOfBirth, token);
            if (yakeenClientOutput.ErrorCode != BaseOutput<YakeenSaudiOrNonSauidiByNinOutPutDTO>.ErrorCodes.Success)
                throw new AppException(AuthExceptionEnum.YakeenClientNotFound);

            var yakeenAddresssOutput = await _YakeenService.SaudiOrNonSaudiAddressByNin(request.request.ClientId, request.request.ClientDateOfBirth, token);
            if (yakeenAddresssOutput.ErrorCode != BaseOutput<PersonNationalAddressInfoOutPutDTO>.ErrorCodes.Success)
            {
                await _unitOfWork.Notification.AddAsync(new Auth.Core.Entities.Integeration.Notification.Notification()
                {
                    InfoId = _globalInfo.UserId,
                    IsPendding = true,
                    Message_Ar = ResourcesHepler.GetTranslation("NationalAddressNotifyMessage").Replace("#NAME#", _globalInfo.UserName),
                    Message_En = ResourcesHepler.GetTranslation("NationalAddressNotifyMessage").Replace("#NAME#", _globalInfo.UserName),
                    UserId = _globalInfo.UserId
                }, token);
                await _unitOfWork.CompleteAsync(token);
                result.Success = false;
                return result;
            }

            var clientStatus = await _mediator.Send(new BlackListQuery(request.request.ClientId, _globalInfo.channel, _globalInfo.Lang), token);
            if (clientStatus.ErrorCode == BaseOutput<GetClientStatusOutput>.ErrorCodes.Success &&
                clientStatus.Result.Blocked)            
                throw new AppException(AuthExceptionEnum.UserDeleted);            

            var verificationRes = await _mobileVerificationService.VerifyMobileNumber(
                MobileVerificationInPutDTO.Create(id: request.request.ClientId, mobile: request.request.PhoneNumber), token);
            
            // Check if verification was successful and the person is the owner of the mobile number
            if (verificationRes.ErrorCode != BaseOutput<MobileVerificationOutPutDTO>.ErrorCodes.Success ||
                verificationRes.Result == null ||
                !verificationRes.Result.isOwner)
                throw new AppException(AuthExceptionEnum.PhoneNumberNotCorrect);

            string otp = _utilities.GetOtpRandom().ToString();
            var sendSmsRes = await SendOtpSms(null, request.request.ClientId, request.request.Email, request.request.PhoneNumber, otp, SMSMethodEnum.RegisterOTP, request.request.ProductType, token);
            if (!sendSmsRes)
                throw new AppException(AuthExceptionEnum.SendSMSFailed);

            result.Success = true;
            if (_settings.Environment.ToLower() == "testing")
            {
                result.OTP = otp;
            }
            return result;
        }

        private async Task<bool> SendOtpSms(string userId, string nin, string email, string mobile, string otp, SMSMethodEnum method, int productType, CancellationToken token)
        {
            try
            {
                UserOTP newOtp = UserOTP.CreateCreditUserOTP(method.ToString(), nin, mobile, email, otp, _settings.Settings.OtpExpiryDateMinutes);

                string otpMessage = string.Empty;
                switch (method)
                {
                    case SMSMethodEnum.RegisterOTP:
                        otpMessage = "SMSVerifyOtpRegister";
                        break;
                    case SMSMethodEnum.ResetPassword:
                    case SMSMethodEnum.ForgetPassword:
                        otpMessage = "SMSForgetResetPassword";
                        break;
                    case SMSMethodEnum.LoginOTP:
                        otpMessage = "SMSLogin";
                        break;
                }
                var smsModel = new AuthSMSRequestDTO
                {
                    PhoneNumber = mobile,
                    ReferenceId = nin,
                    Otp = otp,
                    Email = email,
                    Method = method.ToString(),
                    Module = AppEnum.HomeLoan.ToString(),
                    SmsTemplate = otpMessage,
                    ProductType = productType,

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
                throw new AppException(AuthExceptionEnum.SendSMSFailed);
            }
        }

    }
}

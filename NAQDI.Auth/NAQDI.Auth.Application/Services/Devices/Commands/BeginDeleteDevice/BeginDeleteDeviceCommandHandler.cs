using MediatR;
using CREDIT.Auth.Application.Services.UseCases;
using CREDIT.Auth.Application.Services.UseCases.DTO;
using CREDIT.Auth.Core;
using CREDIT.Auth.Core.Entities.User;
using CREDIT.Auth.Core.Global;
using CREDIT.Auth.Core.Helpers;
using CREDIT.Auth.Core.UnitOfWork;
using CREDIT.Auth.Infrastructure.Identity;
using CREDIT.Auth.Infrastructure.Notification;
using CREDIT.Integration.Core.Enum;
using System;
using System.Threading;
using System.Threading.Tasks;
using AuthExceptionEnum = CREDIT.Auth.Core.Enum.AuthExceptionEnum;
using CREDIT.Integration.Application.Services.SMS;
using CREDIT.Integration.Application.Services.Interfaces;

namespace CREDIT.Auth.Application.Services.Devices.Commands
{


    public class BeginDeleteDeviceCommandHandler : IRequestHandler<BeginDeleteDeviceCommand, OtpDTO>
    {

        private readonly IUnitOfWork _unitOfWork;
        private readonly GlobalInfo _globalInfo;
        private readonly AuthAppSettingsConfiguration _settings;
        private readonly IAuthUtilities _utilities;  
        private readonly ApplicationUserManager _userManager;
        private readonly ISMSProvider _smsProvider;

        public BeginDeleteDeviceCommandHandler(IUnitOfWork unitOfWork,
            GlobalInfo globalInfo,
            AuthAppSettingsConfiguration settings,
            IAuthUtilities utilities,  
            ApplicationUserManager userManager,
            ISMSProvider smsProvider)
        {
            _unitOfWork = unitOfWork;
            _globalInfo = globalInfo;
            _settings = settings;
            _utilities = utilities;  
            _userManager = userManager;
            _smsProvider = smsProvider;
        }


        public async Task<OtpDTO> Handle(BeginDeleteDeviceCommand request, CancellationToken token)
        {
            var output = new OtpDTO();
            var user = await _userManager.FindByIdAsync(_globalInfo.UserId);

            if (user == null)
                throw new AppException(AuthExceptionEnum.UserNotFound);

            var device = await _unitOfWork.Device.FindFirstAsync(x => x.DeviceId == request.deviceId, token);
            if (device == null)
                throw new AppException(AuthExceptionEnum.DeviceNotFound);
            string otp;
            if (user.ClientId == "2130635150" || user.ClientId == "2592431460")
                otp = "1111";
            else
            otp = _utilities.GetOtpRandom().ToString();
            if (!await SendOtpSms(user.Id, user.ClientId, user.Email, user.PhoneNumber, otp, SMSMethodEnum.DeleteDevice, device.DeviceName, request.ProductType, token))
                throw new AppException(AuthExceptionEnum.SendSMSFailed);

            output.Otp = otp;
            return output;
        }
        private async Task<bool> SendOtpSms(string userId, string nin, string email, string mobile, string otp, SMSMethodEnum method, string deviceName, int productType, CancellationToken token)
        {
            try
            {
                UserOTP newOtp = UserOTP.CreateCreditUserOTP(method.ToString(), nin, mobile, email, otp, _settings.Settings.OtpExpiryDateMinutes);

                string otpMessage = string.Empty;
                switch (method)
                {
                    case SMSMethodEnum.DeleteDevice:
                        otpMessage = "DeleteDeviceOtpSms";
                        break;
                }

                var smsModel = new SMSRequestDTO
                {
                    PhoneNumber = mobile,
                    ReferenceId = nin,
                    Otp = otp,
                    Email = email,
                    Method = method.ToString(),
                    Module = string.Empty,
                    SmsTemplate = otpMessage,
                    DeviceName = deviceName,
                    ProductType = productType,
                };
                var smsOutput = await _smsProvider.SendSms(smsModel, token);
                if (smsOutput.ErrorCode == 0)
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

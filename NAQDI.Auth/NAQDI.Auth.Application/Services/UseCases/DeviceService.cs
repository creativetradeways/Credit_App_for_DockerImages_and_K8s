//using System;
//using System.IO;
//using System.Threading.Tasks;
//using CREDIT.Auth.Core.Dto.IDto;
//using CREDIT.Auth.Core.Helpers;
//using Microsoft.AspNetCore.Http;
//using System.Globalization;
//using CREDIT.Auth.Core.Dto.Authentication.OutPut;
//using System.Linq;
//using Microsoft.VisualBasic;
//using System.Collections.Generic;
//using CREDIT.Auth.Application.Services.UseCases.DTO;
//using CREDIT.Auth.Core.UnitOfWork;
//using CREDIT.Auth.Core.Repositories.Base;
//using CREDIT.Auth.Core.Global;
//using CREDIT.Auth.Core;
//using CREDIT.Auth.Core.Enum;
//using CREDIT.Auth.Core.Entities.Profile;
//using CREDIT.Auth.Infrastructure.Helpers;
//using Newtonsoft.Json.Linq; 
//using Microsoft.AspNetCore.Identity;
//using CREDIT.Auth.Infrastructure.Identity; 
//using CREDIT.Auth.Core.Dto.Authentication.Input;
//using CREDIT.Auth.Core.Entities.User;
//using CREDIT.Auth.Infrastructure.Notification;
//using System.ComponentModel.DataAnnotations;
//using System.Threading;
//using CREDIT.Integration.Application.Integration.Services.Integration.Interfaces;
//using CREDIT.Integration.Core.Enum;
//using ExceptionEnum = CREDIT.Auth.Core.Enum.ExceptionEnum;
//using CREDIT.Integration.Application.Services.Integration.DTO;
//using CREDIT.Auth.Application.Services.UseCases;
//using CREDIT.Core.Enum;
//using Notification_Type = CREDIT.Auth.Core.Enum.Notification_Type;
//using CREDIT.Core.Entities.Lookups;

//namespace CREDIT.Auth.Application.Services.UseCases
//{

//    public class DeviceService : IDeviceService
//    {
//        private readonly IUnitOfWork _unitOfWork;
//        private readonly GlobalInfo _globalInfo;
//        private readonly AppSettingsConfiguration _settings;
//        private readonly IUtilities _utilities;
//        private readonly INotificationService _notificationService; 
//        private readonly IEmailNotification _mailSender;
//        private readonly ApplicationUserManager _userManager;
//        private readonly ISMSProvider _smsProvider;

//        public DeviceService(IUnitOfWork unitOfWork,
//            GlobalInfo globalInfo,
//            AppSettingsConfiguration settings,
//            IUtilities utilities,
//            INotificationService notificationService,
//            IEmailNotification mailSender,
//            ApplicationUserManager userManager,
//			ISMSProvider smsProvider )
//        {
//            _unitOfWork = unitOfWork;
//            _globalInfo = globalInfo;
//            _settings = settings;
//            _utilities = utilities;
//            _notificationService = notificationService; 
//            _mailSender = mailSender;
//            _userManager = userManager;
//            _smsProvider = smsProvider;
//        }

//        public async Task<List<DeviceDTO>> GetUserDevices(  CancellationToken token)
//        {
//            var data = await _unitOfWork.Device.FindAsync(x => x.CreateUser == _globalInfo.UserId && x.IsDeleted == false , token);
//            return MapDevices(data);
//        }

//        public async Task<List<DeviceDTO>> GetUserDevices(string userId, CancellationToken token)
//        {
//            var data = await _unitOfWork.Device.FindAsync(x => x.CreateUser == userId && x.IsDeleted == false , token);
//            return MapDevices(data);
//        }

//        public async Task<bool> AddWebDevice(string deviceId, string userAgent, CancellationToken token)
//        {
//            await InsertWebDeviceToDB(deviceId, userAgent, _globalInfo.UserId , token);
//            return true;
//        }

//        public async Task<bool> AddWebDevice(string deviceId, string userAgent, string userId, CancellationToken token)
//        {
//            await InsertWebDeviceToDB(deviceId, userAgent, userId, token);
//            return true;
//        }

//        public async Task<bool> AddMobileDevice(string deviceId, string userAgent, string channel, string version, string deviceModel, string deviceType, string userId, CancellationToken token)
//        {
//            await InsertMobileDeviceToDB(deviceId, userAgent, channel, version, deviceModel, deviceType, userId ,token);
//            return true;
//        }

        

//        public async Task<OtpDTO> BeginDeleteDevice(string deviceId,  int ProductType, CancellationToken token)
//        {
//            var output = new OtpDTO();
//            var user = await _userManager.FindByIdAsync(_globalInfo.UserId);

//            if (user == null)
//                throw new AppException(ExceptionEnum.UserNotFound);

//            var device = await _unitOfWork.Device.FindFirstAsync(x => x.DeviceId == deviceId, token);
//            if (device == null)
//                throw new AppException(ExceptionEnum.DeviceNotFound);

//            string otp = _utilities.GetOtpRandom().ToString();
//            if (!await SendOtpSms(user.Id, user.ClientId, user.Email, user.PhoneNumber, otp, SMSMethodEnum.DeleteDevice, device.DeviceName , ProductType,token))
//                throw new AppException(ExceptionEnum.SendSMSFailed);

//            output.Otp = otp;
//            return output;
//        }

//        public async Task<bool> DeleteDevice(string deviceId,   int ProductType, CancellationToken token)
//        {
//            var device = await _unitOfWork.Device.FindFirstAsync(x => x.DeviceId == deviceId && x.CreateUser == _globalInfo.UserId && x.IsDeleted == false, token);

//            if (device == null)
//                return false;

//            device.IsDeleted = true;
//            device.DeleteUserId = _globalInfo.UserId;

//            await _unitOfWork.CompleteAsync(token);

//            var user = await _userManager.FindByIdAsync(_globalInfo.UserId);


//            string deviceName = GetDeviceName(device);

//            var msgEn = $"Dear, Your Device {deviceName}, was removed successfully on {DateTime.Now.DayOfWeek} {DateTime.Now.Date}";
//            var msgAr = $"عزيزي، جهازك {deviceName}، تمت ازالته بنجاح في يوم {DateTime.Now.DayOfWeek} {DateTime.Now.Date}";

//            await _notificationService.SentToUser(msgAr, msgEn, user.Id, Notification_Type.AccountCreation.GetHashCode(), token);

//            var input =   CREDIT.Auth.Core.Dto.Email.Input.SendEmailInputDto.Create(
//                Lang: GlobalInfo.lang,
//                 UserId: user.Id,
//                 QuotationNo: "",
//                 CreateionDate: "",
//                 Status: "",
//                 Type: ProductTypeEnum.PersonalLoan.ToString(),
//                 Provider: "",
//                 Method: EN_MailMethodsEnum.DecactivateEmail,
//                 To: user.Email,
//                 ClientId: user.ClientId,
//                 ProductTypeId: ProductType,
//                 Token: "",
//                 Message: GlobalInfo.LangIsArabic() ? msgAr : msgEn
//                );
             
//            var res = await _mailSender.SendMailAsync(input, token);
//            if (!res)
//                throw new AppException(ExceptionEnum.SendMailFailed);

//            var smsModel = new SMSRequestDTO
//            {
//                PhoneNumber = user.PhoneNumber,
//                ReferenceId = user.ClientId,
//                Method = string.Empty,
//                Otp = string.Empty,
//                Email = user.Email,
//                SmsTemplate = "DeleteDevice",
//                Module = string.Empty,
//                MessageBody = GlobalInfo.LangIsArabic() ? msgAr : msgEn,
//                DeviceName = deviceId,
//                ProductType = ProductType
//            };
//            var smsOutput = await _smsProvider.SendSms(smsModel, token);

//            return true;
//        }

//        private async Task InsertWebDeviceToDB(string deviceId, string userAgent, string userId, CancellationToken token)
//        {
//            (string OS, string osBrief, string device, string brand, string model, string browser) data = _utilities.GetDeviceData(userAgent);
            
//            var device = new Device();
//            device.DeviceId = deviceId;
//            device.UserAgent = userAgent;
//            device.DeviceName = data.device;
//            device.OperatingSystem = data.OS;
//            device.OperatingSystemBrief = data.osBrief;

//            device.Brand = data.brand;
//            device.Model = data.model;
//            device.Browser = data.browser;

//            device.CreateUser = userId;
//            device.CreateDate = DateTime.Now;

//            await _unitOfWork.Device.AddAsync(device , token);
//            await _unitOfWork.CompleteAsync(token);
//        }

//        private async Task InsertMobileDeviceToDB(string deviceId, string userAgent, string channel, string version, string deviceModelUniqueNumber, string deviceType, string userId , CancellationToken token)
//        {
//            var device = new Device();
//            device.DeviceId = deviceId;
            
//            device.MobileChannel = channel;
//            device.MobileVersion = version;
//            device.MobileDeviceModelUniqueNumber = deviceModelUniqueNumber;
//            device.MobileDeviceType = deviceType;
//            device.UserAgent = userAgent;

//            device.CreateUser = userId;
//            device.CreateDate = DateTime.Now;

//            await _unitOfWork.Device.AddAsync(device,token );
//            await _unitOfWork.CompleteAsync(token);
//        }
//        private static List<DeviceDTO> MapDevices(IList<Device> data)
//        {
//            return (from d in data
//                    select new DeviceDTO
//                    {
//                        DeviceId = d.DeviceId,
//                        DeviceName = GetDeviceName(d)
//                    }).ToList();
//        }

//        private static string GetDeviceName(Device d)
//        {
//            return string.IsNullOrEmpty(d.MobileDeviceModelUniqueNumber) ? 
//                d.DeviceName +". " + d.OperatingSystemBrief + ". " + d.Browser : 
//                d.MobileDeviceType + ". " + d.MobileChannel + ". " + d.MobileVersion;
//        }

//        private async Task<bool> SendOtpSms(string userId, string nin, string email, string mobile, string otp, SMSMethodEnum method, string deviceName, int productType , CancellationToken token)
//        {
//            try
//            {
//                UserOTP newOtp = UserOTP.CreateUserOTP(method.ToString(), nin, mobile, email, otp, _settings.ExpirySettings.OtpExpiryDateMinutes);
                
//                string otpMessage = string.Empty;
//                switch (method)
//                {
//                    case SMSMethodEnum.DeleteDevice:
//                        otpMessage = "DeleteDeviceOtpSms";
//                        break;
//                }

//                var smsModel = new SMSRequestDTO
//                {
//                    PhoneNumber = mobile,
//                    ReferenceId = nin,
//                    Otp = otp,
//                    Email = email,
//                    Method = method.ToString(),
//                    Module = string.Empty,
//                    SmsTemplate = otpMessage,
//                    DeviceName = deviceName,
//                    ProductType = productType,
//                };
//                var smsOutput = await _smsProvider.SendSms(smsModel,token );
//                if (smsOutput.ErrorCode == 0)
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
//    }
//}
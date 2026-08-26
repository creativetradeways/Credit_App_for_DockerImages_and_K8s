using CREDIT.Auth.Application.Services.Devices.Commands;
using CREDIT.Auth.Application.Services.Devices.Queries;
using CREDIT.Auth.Application.Services.Ticket.Queries.SentToUser;
using CREDIT.Auth.Core;
using CREDIT.Auth.Core.Dto.Authentication.Input;
using CREDIT.Auth.Core.Dto.SMS;
using CREDIT.Auth.Core.Entities.Identity;
using CREDIT.Auth.Core.Entities.Profile;
using CREDIT.Auth.Core.Enum;
using CREDIT.Auth.Core.Global;
using CREDIT.Auth.Core.Helpers;
using CREDIT.Auth.Core.UnitOfWork;
using CREDIT.Auth.Infrastructure.Resources;
using CREDIT.Core.Entities.Users;
using CREDIT.Core.Enum;
using CREDIT.Integration.Core.Enum;
using DeviceDetectorNET.Parser.Device;
using MediatR;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using YamlDotNet.Core;
namespace CREDIT.Auth.Application.Services.Devices.Services
{
    public class DeviceService : IDeviceService
    {
        private readonly IMediator _mediator;
        private readonly AuthAppSettingsConfiguration _settings;
        private readonly IAuthEmailNotification _mailSender;
        private readonly IAuthSmsNotification _smsProvider;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAuthUtilities _utilities;
        public DeviceService(IMediator mediator, AuthAppSettingsConfiguration settings, IAuthEmailNotification mailSender, IAuthSmsNotification smsProvider, IUnitOfWork unitOfWork, IAuthUtilities utilities)
        {
            _mediator = mediator;
            _settings = settings;
            _mailSender = mailSender;
            _smsProvider = smsProvider;
            _unitOfWork = unitOfWork;
            _utilities = utilities;
        }

        public async Task ManageUserDevices(DeviceDto model, ApplicationUser<string> user, string userAgent, CancellationToken token)
        {
            var userDevices = await _mediator.Send(new GetUserDevicesWithUserIdQuery(user.Id), token);
            //if (userDevices.Exists(x => x.DeviceId == model.DeviceId))
            //    return;

            if (userDevices.Count >= Convert.ToInt32(_settings.AuthenticationSettings.MaxDevicesForUser))
            {
                await SendNotificationsForMaxDevicesForUserReached(model, user, token);
                throw new AppException(AuthExceptionEnum.MaxDevicesForUserReached);
            }


         


            IEnumerable<Device> sameDevice;

            if (string.IsNullOrEmpty(model.DeviceModel))
            {
                (string OS, string osBrief, string device, string brand, string model, string browser) data = _utilities.GetDeviceData(userAgent);
                sameDevice = await _unitOfWork.Device.FindAsync(x =>
                    x.CreateUser == user.Id &&
                    x.DeviceName == data.device &&
                    x.Browser == data.browser &&
                    x.OperatingSystemBrief == data.osBrief &&
                    x.IsDeleted == false, token);
            }
            else
            {
                sameDevice = await _unitOfWork.Device.FindAsync(x =>
                    x.CreateUser == user.Id &&
                    x.MobileVersion == model.Version &&
                    x.MobileDeviceModelUniqueNumber == model.DeviceModel &&
                    x.MobileDeviceType == model.DeviceType &&
                    x.IsDeleted == false, token);
            }

            if (sameDevice.Count() == 0)
            {
                await SendLoginFromNewDeviceNotifications(model, user, userAgent, token);
                await AddDevice(user, userAgent, model, token);
            }



            // if (userDevices.Count > 0)
            // await SendLoginFromNewDeviceNotifications(model, user, userAgent, token);

            //await AddDevice(user, userAgent, model, token);
        }
        private async Task SendNotificationsForMaxDevicesForUserReached(DeviceDto model, ApplicationUser<string> user, CancellationToken token)
        {
            var input = CREDIT.Auth.Core.Dto.Email.Input.AuthSendEmailInputDto.Create(
                  Lang: GlobalInfo.lang,
                 UserId: user.Id,
                 QuotationNo: "",
                 CreateionDate: "",
                 Status: "",
                 Type: ProductTypeEnum.PersonalLoan.ToString(),
                 Provider: "",
                 Method: EN_MailMethodsEnum.MaxDevicesForUserReached,
                 To: user.Email,
                 ClientId: user.ClientId,
                 ProductTypeId: model.ProductType,
                 Token: ""//,
                          // Message: ""
                );
            var res = await _mailSender.SendMailAsync(input, token);
            if (!res.IsSuccessStatusCode)
                throw new AppException(AuthExceptionEnum.SendMailFailed);



            var smsModel = new AuthSMSRequestDTO
            {
                DeviceName = model.DeviceType,
                PhoneNumber = user.PhoneNumber,
                ReferenceId = user.ClientId,
                Method = string.Empty,
                Otp = string.Empty,
                Email = user.Email,
                SmsTemplate = "MaxDevicesForUserReachedEmailBody",
                Module = string.Empty,
                ProductType = model.ProductType,

            };
            var smsOutput = await _smsProvider.SendSmsAsync(smsModel, token);

            var messageNotification_ar = ResourcesHepler.GetMessageByKeyAndCulture("MaxDevicesForUserReachedEmailBody", new CultureInfo("ar"));
            var messageNotification_en = ResourcesHepler.GetMessageByKeyAndCulture("MaxDevicesForUserReachedEmailBody", new CultureInfo("en"));

            await _mediator.Send(new SentToUserQuery(messageNotification_ar, messageNotification_en, user.Id, Core.Enum.Notification_Type.LoginDifferentDevice.GetHashCode(), "", ""), token);
        }
        private async Task AddDevice(ApplicationUser<string> user, string userAgent, DeviceDto model, CancellationToken token)
        {
            if (string.IsNullOrEmpty(model.DeviceModel))//PC with web browser
                await _mediator.Send(new AddWebDeviceWithUserIdCommand(model.DeviceId, userAgent, user.Id), token);

            else if (!string.IsNullOrEmpty(model.DeviceModel))//mobile device
                await _mediator.Send(new AddMobileDeviceCommand(model.DeviceId, userAgent, model.Channel, model.Version, model.DeviceModel, model.DeviceType, user.Id), token);
        }
        private async Task SendLoginFromNewDeviceNotifications(DeviceDto model, ApplicationUser<string> user, string userAgent, CancellationToken token)
        {
            var input = CREDIT.Auth.Core.Dto.Email.Input.AuthSendEmailInputDto.Create(
                  Lang: GlobalInfo.lang,
                 UserId: user.Id,
                 QuotationNo: "",
                 CreateionDate: "",
                 Status: "",
                 Type: ProductTypeEnum.PersonalLoan.ToString(),
                 Provider: "",
                 Method: EN_MailMethodsEnum.NewLogin,
                 To: user.Email,
                 ClientId: user.ClientId,
                 ProductTypeId: model.ProductType,
                 Token: ""//,
                          // Message: ""
                );
            var res = await _mailSender.SendMailAsync(input, token);
            if (!res.IsSuccessStatusCode)
                throw new AppException(AuthExceptionEnum.SendMailFailed);


            var smsModel = new AuthSMSRequestDTO
            {
                DeviceName = model.DeviceType,
                PhoneNumber = user.PhoneNumber,
                ReferenceId = user.ClientId,
                Method = string.Empty,
                Otp = string.Empty,
                Email = user.Email,
                SmsTemplate = "SMSLoginFromNewDevice",
                Module = string.Empty,
                ProductType = model.ProductType
            };
            var smsOutput = await _smsProvider.SendSmsAsync(smsModel, token);

            var messageNotification_ar = $"عزيزي {user.Email} " +
                $"لقد رصدنا عملية تسجيل دخول جديدة إلى حسابك على منصة كردت بواسطة  " +
                $"{model.DeviceType} في {DateTime.Today.DayOfWeek} {DateTime.Now.Date}";

            var messageNotification_en = $"Dear {user.Email} you logged in with new devise to your CREDIT account via the {model.DeviceType} device on {DateTime.Today.DayOfWeek} {DateTime.Now.Date}";

            await _mediator.Send(new SentToUserQuery(messageNotification_ar, messageNotification_en, user.Id, Core.Enum.Notification_Type.LoginDifferentDevice.GetHashCode()), token);
        }
    }
}

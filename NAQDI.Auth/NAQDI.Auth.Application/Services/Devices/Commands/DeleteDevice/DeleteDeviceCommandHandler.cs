using MediatR;
using CREDIT.Auth.Application.Services.Ticket.Queries.SentToUser;
using CREDIT.Auth.Application.Services.UseCases;
using CREDIT.Auth.Core;
using CREDIT.Auth.Core.Entities.Profile;
using CREDIT.Auth.Core.Global;
using CREDIT.Auth.Core.Helpers;
using CREDIT.Auth.Core.UnitOfWork;
using CREDIT.Auth.Infrastructure.Identity;
using CREDIT.Auth.Infrastructure.Notification;
using CREDIT.Core.Enum;
using CREDIT.Integration.Core.Enum;
using System;
using System.Threading;
using System.Threading.Tasks;
using AuthExceptionEnum = CREDIT.Auth.Core.Enum.AuthExceptionEnum;
using CREDIT.Integration.Application.Services.SMS;
using CREDIT.Integration.Application.Services.Interfaces;

namespace CREDIT.Auth.Application.Services.Devices.Commands
{


    public class DeleteDeviceCommandHandler : IRequestHandler<DeleteDeviceCommand, bool>
    {

        private readonly IUnitOfWork _unitOfWork;
        private readonly GlobalInfo _globalInfo;
        private readonly AuthAppSettingsConfiguration _settings;
        private readonly IAuthUtilities _utilities; 
        private readonly IAuthEmailNotification _mailSender;
        private readonly ApplicationUserManager _userManager;
        private readonly ISMSProvider _smsProvider;
        private readonly IMediator _mediator;

        public DeleteDeviceCommandHandler(IUnitOfWork unitOfWork,
            GlobalInfo globalInfo,
            AuthAppSettingsConfiguration settings,
            IAuthUtilities utilities,
            IAuthEmailNotification mailSender,
            ApplicationUserManager userManager,
            ISMSProvider smsProvider , IMediator  mediator)
        {
            _unitOfWork = unitOfWork;
            _globalInfo = globalInfo;
            _settings = settings;
            _utilities = utilities; 
            _mailSender = mailSender;
            _userManager = userManager;
            _smsProvider = smsProvider;
            _mediator = mediator;
        }


        public async Task<bool> Handle(DeleteDeviceCommand request, CancellationToken token)
        {
            var device = await _unitOfWork.Device.FindFirstAsync(x => x.DeviceId == request.deviceId && x.CreateUser == _globalInfo.UserId && x.IsDeleted == false, token);

            if (device == null)
                return false;

            device.IsDeleted = true;
            device.DeleteUserId = _globalInfo.UserId;

            await _unitOfWork.CompleteAsync(token);

            var user = await _userManager.FindByIdAsync(_globalInfo.UserId);


            string deviceName = GetDeviceName(device);

            var msgEn = $"Dear, Your Device {deviceName}, was removed successfully on {DateTime.Now.DayOfWeek} {DateTime.Now.Date}";
            var msgAr = $"عزيزي، جهازك {deviceName}، تمت ازالته بنجاح في يوم {DateTime.Now.DayOfWeek} {DateTime.Now.Date}";

            await _mediator.Send(new SentToUserQuery(msgAr, msgEn, user.Id, Notification_Type.AccountCreation.GetHashCode(),"",""), token);

            var input = CREDIT.Auth.Core.Dto.Email.Input.AuthSendEmailInputDto.Create(
                Lang: GlobalInfo.lang,
                 UserId: user.Id,
                 QuotationNo: "",
                 CreateionDate: "",
                 Status: "",
                 Type: ProductTypeEnum.PersonalLoan.ToString(),
                 Provider: "",
                 //Method: EN_MailMethodsEnum.DecactivateEmail,
                 Method: EN_MailMethodsEnum.DeleteDevice,
                 To: user.Email,
                 ClientId: user.ClientId,
                 ProductTypeId: request.ProductType,
                 Token: "" //,
             //    Message: GlobalInfo.LangIsArabic() ? msgAr : msgEn
            );

            var res = await _mailSender.SendMailAsync(input, token);
            if (!res.IsSuccessStatusCode)
                throw new AppException(AuthExceptionEnum.SendMailFailed);

            //var smsModel = new SMSRequestDTO
            //{
            //    PhoneNumber = user.PhoneNumber,
            //    ReferenceId = user.ClientId,
            //    Method = string.Empty,
            //    Otp = string.Empty,
            //    Email = user.Email,
            //    SmsTemplate = "DeleteDevice",
            //    Module = string.Empty,
            //   // MessageBody = GlobalInfo.LangIsArabic() ? msgAr : msgEn,
            //    DeviceName = request.deviceId,
            //    ProductType = request.ProductType
            //};
            //var smsOutput = await _smsProvider.SendSms(smsModel, token);

            return true;
        }

        private static string GetDeviceName(Device d)
        {
            return string.IsNullOrEmpty(d.MobileDeviceModelUniqueNumber) ?
                d.DeviceName + ". " + d.OperatingSystemBrief + ". " + d.Browser :
                d.MobileDeviceType + ". " + d.MobileChannel + ". " + d.MobileVersion;
        }
    }
}

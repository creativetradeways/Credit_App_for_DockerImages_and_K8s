using MediatR;
using CREDIT.Auth.Application.Services.UseCases;
using CREDIT.Auth.Core;
using CREDIT.Auth.Core.Entities.Profile;
using CREDIT.Auth.Core.Global;
using CREDIT.Auth.Core.Helpers;
using CREDIT.Auth.Core.UnitOfWork;
using CREDIT.Auth.Infrastructure.Identity;
using CREDIT.Auth.Infrastructure.Notification;
using System;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Integration.Application.Services.Interfaces;

namespace CREDIT.Auth.Application.Services.Devices.Commands
{
    public class AddWebDeviceWithUserIdCommandHandler : IRequestHandler<AddWebDeviceWithUserIdCommand, bool>
    {

        private readonly IUnitOfWork _unitOfWork;
        private readonly GlobalInfo _globalInfo;
        private readonly AuthAppSettingsConfiguration _settings;
        private readonly IAuthUtilities _utilities;  
        private readonly ApplicationUserManager _userManager;
        private readonly ISMSProvider _smsProvider;

        public AddWebDeviceWithUserIdCommandHandler(IUnitOfWork unitOfWork,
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


        public async Task<bool> Handle(AddWebDeviceWithUserIdCommand request, CancellationToken token)
        {
            await InsertWebDeviceToDB(request.deviceId, request.userAgent, request. userId, token);
            return true;
        }
        private async Task InsertWebDeviceToDB(string deviceId, string userAgent, string userId, CancellationToken token)
        {
            (string OS, string osBrief, string device, string brand, string model, string browser) data = _utilities.GetDeviceData(userAgent);

            var sameDevice = await _unitOfWork.Device.FindAsync(x=> 
            x.CreateUser == userId && 
            x.DeviceName == data.device &&
            x.Browser == data.browser &&
            x.OperatingSystemBrief == data.osBrief &&
            x.IsDeleted == false, token);
            if (sameDevice.Count > 0)
            {
                Serilog.Log.Information($"same deviceName:{data.device } browser: {data.browser} OS: {data.osBrief} found, no need to add new device");
                return;
            }

            var device = new Device();
            device.DeviceId = deviceId;
            device.UserAgent = userAgent;
            device.DeviceName = data.device;
            device.OperatingSystem = data.OS;
            device.OperatingSystemBrief = data.osBrief;

            device.Brand = data.brand;
            device.Model = data.model;
            device.Browser = data.browser;

            device.CreateUser = userId;
            device.CreateDate = DateTime.Now;

            await _unitOfWork.Device.AddAsync(device, token);
            await _unitOfWork.CompleteAsync(token);
        }

    }
}

using MediatR;
using CREDIT.Auth.Application.Services.UseCases;
using CREDIT.Auth.Core;
using CREDIT.Auth.Core.Entities.Profile;
using CREDIT.Auth.Core.Global;
using CREDIT.Auth.Core.Helpers;
using CREDIT.Auth.Core.UnitOfWork;
using CREDIT.Auth.Infrastructure.Identity;
using System;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Integration.Application.Services.Interfaces;
using CREDIT.Integration.Core.Dto.Integeration.Simah.OutPut;

namespace CREDIT.Auth.Application.Services.Devices.Commands
{


    public class AddMobileDeviceCommandHandler : IRequestHandler<AddMobileDeviceCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly GlobalInfo _globalInfo;
        private readonly AuthAppSettingsConfiguration _settings;
        private readonly IAuthUtilities _utilities;  
        private readonly ApplicationUserManager _userManager;
        private readonly ISMSProvider _smsProvider;

        public AddMobileDeviceCommandHandler(IUnitOfWork unitOfWork,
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

        public async Task<bool> Handle(AddMobileDeviceCommand request, CancellationToken token)
        {
            await InsertMobileDeviceToDB(request.deviceId, request.userAgent, request.channel, request.version, request.deviceModel, request.deviceType, request.userId, token);
            return true;
        }
        private async Task InsertMobileDeviceToDB(string deviceId, string userAgent, string channel, string version, string deviceModelUniqueNumber, string deviceType, string userId, CancellationToken token)
        {
            var sameDevice = await _unitOfWork.Device.FindAsync(x =>
            x.CreateUser == userId &&
            x.MobileVersion == version &&
            x.MobileDeviceModelUniqueNumber == deviceModelUniqueNumber &&
            x.MobileDeviceType == deviceType &&
            x.IsDeleted == false, token);
            if (sameDevice.Count > 0)
            {
                Serilog.Log.Information($"same MobileDeviceModelUniqueNumber:{deviceModelUniqueNumber} deviceType: {deviceType} version: {version} found, no need to add new device");
                return;
            }

            var device = new Device();
            device.DeviceId = deviceId;

            device.MobileChannel = channel;
            device.MobileVersion = version;
            device.MobileDeviceModelUniqueNumber = deviceModelUniqueNumber;
            device.MobileDeviceType = deviceType;
            device.UserAgent = userAgent;

            device.CreateUser = userId;
            device.CreateDate = DateTime.Now;

            await _unitOfWork.Device.AddAsync(device, token);
            await _unitOfWork.CompleteAsync(token);
        }
    }
}

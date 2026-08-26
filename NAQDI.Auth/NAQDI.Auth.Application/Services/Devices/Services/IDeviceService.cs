using CREDIT.Auth.Core.Dto.Authentication.Input;
using CREDIT.Auth.Core.Entities.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Auth.Application.Services.Devices.Services
{
    public interface IDeviceService
    {
        Task ManageUserDevices(DeviceDto model, ApplicationUser<string> user, string userAgent, CancellationToken token);
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Auth.Application.Services.UseCases.DTO
{
    public class DeviceDTO
    {
        public string DeviceId { set; get; }
        public string UserAgent { set; get; }
        public string DeviceName { set; get; }
        public string MobileDeviceModelUniqueNumber { set; get; }
    }
}

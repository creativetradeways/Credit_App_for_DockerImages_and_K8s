using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Auth.Application.Services.Devices.Services
{
    public class DeviceDto
    {
        public string Channel { get; set; }
        public string Firebasetoken { get; set; }
        public string Version { get; set; }
        public string DeviceModel { get; set; }
        public string DeviceType { get; set; }
        public string DeviceId { get; set; }
        public int ProductType { get; set; }
    }
}

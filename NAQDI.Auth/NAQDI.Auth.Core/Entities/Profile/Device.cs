using CREDIT.Auth.Core.Entities.Base;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Channels;

namespace CREDIT.Auth.Core.Entities.Profile
{
    [Table(nameof(Device))]
    public class Device : FullAuditEntity
    {
        [DisallowNull()]
        public string DeviceId { set; get; }
        public string UserAgent { set; get; }
        public string DeviceName { set; get; }
        public string OperatingSystem { set; get; }
        public string OperatingSystemBrief { get; set; }
        public string Browser { set; get; }
        public string Brand { get; set; }
        public string Model { get; set; }

        public string MobileChannel { get; set; }
        public string MobileVersion { get; set; }
        public string MobileDeviceModelUniqueNumber { get; set; }
        public string MobileDeviceType { get; set; }
    }
}

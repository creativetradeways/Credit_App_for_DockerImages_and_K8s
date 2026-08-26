using System;

namespace NQDI.Admin.Core.IDto.Notification
{
    public class SmsNotificationDto
    {
        public long Id { get; set; }
        public DateTime CreateDate { get; set; }
        public string PhoneNumber { get; set; }
        public string MessageBody { get; set; }
        public string UserId { get; set; }
        public string ClientId { get; set; }
        public bool IsSent { get; set; }
        public DateTime? SentDate { get; set; }
    }
}

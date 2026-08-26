
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NQDI.Admin.Core.IDto.Notification
{
    public class EmailNotificationDto
	{
		public long Id { get; set; } 
        public DateTime CreateDate { get; set; } 
        public string Email { get; set; } 
        public string EmailBody { get; set; } 
        public string EmailSubject { get; set; }
        public string ClientId { get; set; }
        public bool IsSent { get; set; }
        public DateTime SentDate { get; set; }
        public string UserId { get; set; }
    }
}

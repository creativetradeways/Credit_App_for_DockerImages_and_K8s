using System;
using System.ComponentModel.DataAnnotations;

namespace CREDIT.Auth.Core.Dto.IDto.Notification
{
    public class NotificationDto
    {
        public long Id { get; set; }
        [Required]
        [MaxLength(250, ErrorMessage = "Message cannot be more than 250 charachters")]

        public string Message_Ar { get; set; }
        [Required]
        [MaxLength(250, ErrorMessage = "Message cannot be more than 250 charachters")]
        public string Message_En { get; set; }
        public string? InfoId { get; set; }
        public string? InfoDesc { get; set; }
        public DateTime CreateDate { get; set; }
        [Required]
        public string UserId { get; set; }
        public bool IsRead { get; set; }
        public bool IsNafath { get; set; }
        public int Type { set; get; }
        public bool Completed { set; get; }
        
        [Required]
        public string SessionId { get; set; }
        public string ClientId { get; set; }
    }
}

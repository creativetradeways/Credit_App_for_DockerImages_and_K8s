using System.ComponentModel.DataAnnotations;
using CREDIT.Auth.Core.Entities.Base;

namespace CREDIT.Auth.Core.Entities.Integeration.Notification
{
    public class Notification : AuditEntity
    {
        [Required]        
        public string Message_Ar { get; set; }
        
        [Required]        
        public string Message_En { get; set; }
        public string InfoId { get; set; }
        public string InfoDesc { get; set; }

        
        public string UserId { get; set; }
        public string ClientId { get; set; }
        public bool IsRead { get; set; }
        public bool IsPendding { get; set; }
        public bool IsNafath { get; set; }
        public int Type { set; get; }
        public bool Completed { set; get; }
        public string SessionId { get; set; }



    }
}

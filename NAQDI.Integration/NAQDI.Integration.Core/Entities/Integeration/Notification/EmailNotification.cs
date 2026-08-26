
using CREDIT.Integration.Core.Entities.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Integration.Core.Entities.Integeration.Notification
{
    public class EmailNotification : Entity
    {
        [Column(Order = 5)]
        public DateTime CreateDate { get; set; }
        [Required]
        public string Email { get; set; }
        [Required]
        public string EmailBody { get; set; }
        [Required]
        public string EmailSubject { get; set; }
        public string ClientId { get; set; }
        public bool IsSent { get; set; }
        public DateTime SentDate { get; set; }
        public string UserId { get; set; }
        public int ProductTypeId { get; set; }
    }
}

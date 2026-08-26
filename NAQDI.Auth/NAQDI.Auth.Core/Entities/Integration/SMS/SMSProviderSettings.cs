using System;
using System.ComponentModel.DataAnnotations;

namespace CREDIT.Auth.Core.Entities.Integeration.SMS
{
    public class SMSProviderSettings
    {
        [Key]
        public int Id { get; set; }
        public DateTime? CreatedDate { get; set; } = DateTime.Now;
        [MaxLength(450)]
        public string CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; } = DateTime.Now;
        [MaxLength(450)]
        public string ModifiedBy { get; set; }
        [StringLength(50)]
        public string Method { get; set; }
        [StringLength(50)]
        public string Module { get; set; }
        [StringLength(50)]
        public string SMSProvider { get; set; }
    }
}

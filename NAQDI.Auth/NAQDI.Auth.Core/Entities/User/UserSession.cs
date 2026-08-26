using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CREDIT.Auth.Core.Entities.User
{
    [Table("UserSession")]
    public class UserSession
    {
        [Key]
        public int Id { set; get; }
        [StringLength(50)]
        public string SessionId { set; get; }
        [MaxLength(450)]
        public string UserId { set; get; }
        [StringLength(50)]
        public string UserIP { set; get; }
        [StringLength(250)]
        public string UserAgent { set; get; }
        [StringLength(50)]
        public string MacAddress { set; get; }
        public DateTime? CreatedDate { get; set; } = DateTime.Now;
        public string DeviceName { set; get; }

        //[ForeignKey("UserId")]
        //public ApplicationUser User { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Auth.Core.Entities.User
{
    public class UserPassword
    {
        [Key]
        public int Id { set; get; }
        public string Password { set; get; }
        [MaxLength(450)]
        public string UserId { set; get; }
        //[ForeignKey("UserId")]
        //public Applica User { get; set; }

        public DateTime? CreatedDate { get; set; } = DateTime.Now;
        public DateTime? ModifiedDate { get; set; } = DateTime.Now;

    }
}

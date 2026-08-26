using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Auth.Core.Dto.Integeration.Email
{
    public class AuthEmailModelDto
    {
        //public string UserId { set; get; }
        public string UserEmail { set; get; }
        public string PhoneNumber { set; get; }
        //public string Nin { set; get; }
        public string ClientId { set; get; }
        public DateTime? CreatedDate { get; set; } = DateTime.Now;

    }
}

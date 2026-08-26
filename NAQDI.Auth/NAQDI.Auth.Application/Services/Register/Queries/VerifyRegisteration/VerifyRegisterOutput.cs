using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Auth.Application.Services.Register.Queries.VerifyRegisteration
{
    public class VerifyRegisterOutput
    {
        public string NafathCode { get; set; }
        public bool Success { get; set; }
        public string TransId { get; set; }
    }
}

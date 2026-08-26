using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Auth.Core.Dto.Authentication.OutPut
{
    public class ForgetPasswordOutput
    {
        public bool Success { set; get; }
        public string Key { set; get; }
        public string Otp { get; set; }
    }

    public class CompleteForgetPasswordOutput : ForgetPasswordOutput
    {
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Auth.Core.Dto.Authentication.OutPut
{
    public class GenerateForgetPasswordUserOtpOutPut
    { 
        public static GenerateForgetPasswordUserOtpOutPut Create(bool Status, string OTP)
        {
            GenerateForgetPasswordUserOtpOutPut obj = new GenerateForgetPasswordUserOtpOutPut();
            obj.Status = Status;
            obj.OTP = OTP;
            return obj;
        }
        public string OTP { get; set; }
        public bool Status { get; set; }
    }
}

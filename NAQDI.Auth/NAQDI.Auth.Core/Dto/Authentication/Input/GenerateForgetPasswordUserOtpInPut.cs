using Credit.Shared.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Auth.Core.Dto.Authentication.Input
{
    public class GenerateForgetPasswordUserOtpInPut
    {
        //[StringValidation]
        public string Key { get; set; }

        public int ProductType { get; set; }

    }
}

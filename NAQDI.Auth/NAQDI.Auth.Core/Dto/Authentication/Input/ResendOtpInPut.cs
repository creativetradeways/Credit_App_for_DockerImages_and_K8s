using Credit.Shared.Attributes;
using CREDIT.Auth.Core.Enum;
using CREDIT.Integration.Core.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Auth.Core.Dto.Authentication.Input
{
    public class ResendOtpInPut
    {
        [Required(AllowEmptyStrings = false, ErrorMessage = "Client Id Is Required")]
        [ClientIdValidation]
        public string ClientId { set; get; }


        [Required(AllowEmptyStrings = false, ErrorMessage = "Method Is Required")]
        public SMSMethodEnum Method { set; get; }


        [PhoneValidation]
        public string PhoneNumber { set; get; }

        public int ProductType { set; get; }

    }
}

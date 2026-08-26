using Credit.Shared.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Auth.Core.Dto.Authentication.Input
{
    public class ForgetPasswordInput
    {
        [Required(AllowEmptyStrings = false, ErrorMessage = "Mobile Number Is Required")]
        public string MobileNumber { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "National ID Is Required")]
        public string NationalId { get; set; }

        public int ProductType { get; set; }
    }

}

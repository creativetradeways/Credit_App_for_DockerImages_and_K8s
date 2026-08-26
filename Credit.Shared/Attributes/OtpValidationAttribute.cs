using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Credit.Shared.Attributes
{
    public class OtpValidationAttribute : RegularExpressionAttribute
    {
        public OtpValidationAttribute()
            : base(@"^\d{4}$") // Your regular expression
        {
            ErrorMessage = "otp not valid";
        }
    }
}

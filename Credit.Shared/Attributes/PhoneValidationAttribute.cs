using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Credit.Shared.Attributes
{
    public class PhoneValidationAttribute : RegularExpressionAttribute
    {
        public PhoneValidationAttribute()
            : base(@"^(9665)(5|0|3|6|4|9|1|8|7)([0-9]{7})$") // Your regular expression
        {
            ErrorMessage = "phone number not valid";
        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Credit.Shared.Attributes
{
    public class DateOfBirthValidationAttribute : RegularExpressionAttribute
    {
        public DateOfBirthValidationAttribute()
            : base(@"(0?[1-9]|1\d|2\d|3[01])\-(0?[1-9]|1[0-2])\-(13|14|15|16|17|18|19|20)\d{2}$") // Your regular expression
        {
            ErrorMessage = "Birthdate Format not valid";
        }
    }
}

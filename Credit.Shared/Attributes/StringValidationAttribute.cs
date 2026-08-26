using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Credit.Shared.Attributes
{
    public class StringValidationAttribute : RegularExpressionAttribute
    {
        public StringValidationAttribute()
            : base(@"^[a-zA-Z0-9\u0600-\u06FF\s]+$") // Your regular expression
        {
            ErrorMessage = "Invalid characters in string";
        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Credit.Shared.Attributes
{
    public class ActivationKeyValidationAttribute : RegularExpressionAttribute
    {
        public ActivationKeyValidationAttribute()
            : base(@"^[A-Za-z0-9%+/]+$") // Your regular expression
        {
            ErrorMessage = "Invalid characters in activation key";
        }
    }
}

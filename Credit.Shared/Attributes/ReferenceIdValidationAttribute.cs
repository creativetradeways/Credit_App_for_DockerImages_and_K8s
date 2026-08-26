using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Credit.Shared.Attributes
{
    public class ReferenceIdValidationAttribute : RegularExpressionAttribute
    {
        public ReferenceIdValidationAttribute()
            : base(@"^[a-zA-Z0-9\s]+$") // Your regular expression
        {
            ErrorMessage = "Invalid characters in reference id.";
        }
    }
}

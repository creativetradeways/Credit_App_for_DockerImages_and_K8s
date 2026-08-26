using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Credit.Shared.Attributes
{
    public class ExternalIdValidationAttribute : RegularExpressionAttribute
    {
        public ExternalIdValidationAttribute()
            : base(@"^[a-zA-Z0-9\s]+$") // Your regular expression
        {
            ErrorMessage = "Invalid characters in external id.";
        }
    }
}

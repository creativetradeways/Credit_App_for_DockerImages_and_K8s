using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Credit.Shared.Attributes
{
    public class ClientIdValidationAttribute : RegularExpressionAttribute
    {
        public ClientIdValidationAttribute()
            : base(@"^[1-2]{1}[0-9]{9}$") // Your regular expression
        {
            ErrorMessage = "Client Id not valid";
        }
    }
}

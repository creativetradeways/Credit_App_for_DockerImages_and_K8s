using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Credit.Shared.Attributes
{
    public class Base64ValidationAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value == null)
            {
                return ValidationResult.Success;
            }

            if (IsBase64String(value.ToString()))
            {
                return ValidationResult.Success;
            }

            return new ValidationResult("Invalid Base64 encoded string.");
        }

        private bool IsBase64String(string value)
        {
            if (string.IsNullOrWhiteSpace(value) || value.Length % 4 != 0)
            {
                return false;
            }

            try
            {
                Convert.FromBase64String(value);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace Credit.Shared.Attributes
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
    public class PasswordValidationAttribute : ValidationAttribute
    {
        public int MinLength { get; set; } = 8;
        public int MaxLength { get; set; } = 20;
        public bool RequireUppercase { get; set; } = true;
        public bool RequireLowercase { get; set; } = true;
        public bool RequireDigit { get; set; } = true;
        public bool RequireNonAlphanumeric { get; set; } = true;

        public override bool IsValid(object value)
        {
            if (value == null)
                return false;

            string password = value.ToString();

            if (password.Length < MinLength || password.Length > MaxLength)
                return false;

            if (RequireUppercase && !Regex.IsMatch(password, @"[A-Z]"))
                return false;

            if (RequireLowercase && !Regex.IsMatch(password, @"[a-z]"))
                return false;

            if (RequireDigit && !Regex.IsMatch(password, @"\d"))
                return false;

            if (RequireNonAlphanumeric && !Regex.IsMatch(password, @"\W"))
                return false;

            return true;
        }

        public override string FormatErrorMessage(string name)
        {
            return $"{name} must be between {MinLength} and {MaxLength} characters, and include at least one uppercase letter, one lowercase letter, one digit, and one non-alphanumeric character.";
        }
    }
}

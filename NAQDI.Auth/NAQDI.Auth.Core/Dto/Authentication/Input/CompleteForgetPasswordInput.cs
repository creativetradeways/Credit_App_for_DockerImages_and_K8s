using Credit.Shared.Attributes;
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace CREDIT.Auth.Core.Dto.Authentication.Input
{
    public class CompleteForgetPasswordInput
    {
        [Required(AllowEmptyStrings = false, ErrorMessage = "Password Is Required")]
        [PasswordValidationAttribute]
        public string Password { get; set; }


        [Required(AllowEmptyStrings = false, ErrorMessage = "Confirm Password Is Required")]
        [Compare("Password", ErrorMessage = "Passwords Not Matches")]
        //[PasswordValidationAttribute]
        public string ConfirmPassword { get; set; }


        [Required(AllowEmptyStrings = false, ErrorMessage = "Key Is Required")]
        public string Key { set; get; }

        
        [Required(AllowEmptyStrings = false, ErrorMessage = "OTP Is Required")]
        [OtpValidation]
        public string OTP { get; set; }

        public int ProductType { get; set; }
    }

}

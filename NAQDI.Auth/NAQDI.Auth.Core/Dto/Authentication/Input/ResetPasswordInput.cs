using Credit.Shared.Attributes;
using System.ComponentModel.DataAnnotations;

namespace CREDIT.Auth.Core.Dto.Authentication.Input
{
    public class ResetPasswordInput
    {
        [Required(ErrorMessage = "Old Password is required")]
        [PasswordValidation]
        public string OldPassword { get; set; }


        [Required(ErrorMessage = "New Password is required")]
        [PasswordValidation]
        public string NewPassword { get; set; }


        [Required(ErrorMessage = "ConfirmPassword is required")]
        [Compare("NewPassword", ErrorMessage = "Passwords Not Match")]
        [PasswordValidation]
        public string ConfirmPassword { get; set; }

        public int ProductType { set; get; }
    }
}

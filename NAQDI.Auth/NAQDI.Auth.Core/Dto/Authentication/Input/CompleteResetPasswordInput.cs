using Credit.Shared.Attributes;
using System.ComponentModel.DataAnnotations;

namespace CREDIT.Auth.Core.Dto.Authentication.Input
{
    public class CompleteResetPasswordInput : ResetPasswordInput
    {
        [Required(ErrorMessage = "OTP is required")]
        [OtpValidation]
        public string OTP { get; set; }
    }
}

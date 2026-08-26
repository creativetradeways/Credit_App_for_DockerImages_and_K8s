using Credit.Shared.Attributes;
using System.ComponentModel.DataAnnotations;
using System.Numerics;

namespace CREDIT.Auth.Core.Dto.Authentication.Input
{
    public class BeginRegisterInput
    {
        [Required(AllowEmptyStrings = false, ErrorMessage = "Email is required")]
        [EmailValidationAttribute]
        public string Email { get; set; }


        [Required(AllowEmptyStrings = false, ErrorMessage = "Phone Number Is Required")]
        [PhoneValidationAttribute]
        public string PhoneNumber { get; set; }


        [Required(AllowEmptyStrings = false, ErrorMessage = "Client Id Is Required")]
        [ClientIdValidation]
        public string ClientId { set; get; }


        [Required(AllowEmptyStrings = false, ErrorMessage = "Client Birthdate Is Required")]
        [DateOfBirthValidation]
        public string ClientDateOfBirth { set; get; }


        [Required(AllowEmptyStrings = false, ErrorMessage = "Password is required")]
        [PasswordValidationAttribute]
        public string Password { get; set; }


        [Required(ErrorMessage = "disclaimer is required")]
        public bool Disclaimer { get; set; }
        public int ProductType { get; set; }

        public bool isHijriDate { get; set; } = false;

    }
}

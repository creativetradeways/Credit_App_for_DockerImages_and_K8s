using Credit.Shared.Attributes;
using System.ComponentModel.DataAnnotations;

namespace CREDIT.Auth.Core.Dto.Authentication.Input
{
    public class BeginPINRegisterationInput
    {
        [Required(AllowEmptyStrings = false, ErrorMessage = "Client Id Is Required")]
        [ClientIdValidation]
        public string ClientId { set; get; }


        [Required(ErrorMessage = "PIN is required")]
     //   [PasswordValidationAttribute]
        public string PIN { get; set; }
    }
}

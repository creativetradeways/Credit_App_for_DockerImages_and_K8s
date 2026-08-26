using Credit.Shared.Attributes;
using System.ComponentModel.DataAnnotations;

namespace CREDIT.Auth.Core.Dto.Authentication.Input
{
    public class BeginLoginInput
    {

        //[Required(ErrorMessage = "Email is required")]
        //[RegularExpression(@"^[a-zA-Z0-9.!#$%&'*+/=?^_`{|}~-]+@[a-zA-Z0-9](?:[a-zA-Z0-9-]{0,61}[a-zA-Z0-9])?(?:\.[a-zA-Z0-9](?:[a-zA-Z0-9-]{0,61}[a-zA-Z0-9])?)*$", ErrorMessage = "Email not valid")]
        //public string Email { get; set; }
        [Required(AllowEmptyStrings = false, ErrorMessage = "Client Id Is Required")]
        [ClientIdValidation]
        public string ClientId { set; get; }


        [Required(ErrorMessage = "Password is required")]
        [PasswordValidationAttribute]
        public string Password { get; set; }


        [Required(ErrorMessage = "ProductType is required")]
        public int ProductType { get; set; }

        // [Required(ErrorMessage = "disclaimer is required")]
        //   public bool Disclaimer { get; set; }
        #region mobile device data
        public string Channel { get; set; }
        public string Firebasetoken { get; set; }
        public string Version { get; set; }
        public string DeviceModel { get; set; } 
        public string DeviceType { get; set; }
        public string DeviceId { get; set; }

        #endregion

    }
}

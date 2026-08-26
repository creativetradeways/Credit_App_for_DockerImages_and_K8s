using Credit.Shared.Attributes;
using System.ComponentModel.DataAnnotations;
using System.Net;

namespace CREDIT.Auth.Core.Dto.Authentication.Input
{
    public class EndLoginInput
    {
        [Required(AllowEmptyStrings = false, ErrorMessage = "Client Id Is Required")]
        [ClientIdValidation]
        public string ClientId { set; get; }


        [Required(AllowEmptyStrings = false, ErrorMessage = "Otp Is Required")]
        [OtpValidation]
        public string Otp { get; set; }

        public string DeviceId { get; set; }


        //[Required(ErrorMessage = "disclaimer is required")]
        //public bool Disclaimer { get; set; }

    }
}

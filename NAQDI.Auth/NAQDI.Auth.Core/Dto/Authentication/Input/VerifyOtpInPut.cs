using Credit.Shared.Attributes;
using CREDIT.Auth.Core.Enum;
using CREDIT.Integration.Core.Enum;
using System.ComponentModel.DataAnnotations;

namespace CREDIT.Auth.Core.Dto.Authentication.Input
{
    public class VerifyOtpInPut
    {
        [Required(AllowEmptyStrings = false, ErrorMessage = "Client Id Is Required")]
        [ClientIdValidation]
        public string ClientId { set; get; }


        [Required(AllowEmptyStrings = false, ErrorMessage = "Method Is Required")]
        public SMSMethodEnum Method { set; get; }


        [OtpValidation]
        public string Otp { set; get; } 

    }
}

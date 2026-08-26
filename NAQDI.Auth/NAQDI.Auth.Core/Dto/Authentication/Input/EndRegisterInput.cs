using Credit.Shared.Attributes;
using System.ComponentModel.DataAnnotations;

namespace CREDIT.Auth.Core.Dto.Authentication.Input
{
    public class EndRegisterInput : BeginRegisterInput
    {

        [Required(AllowEmptyStrings = false, ErrorMessage = "OTP is required")]
        [OtpValidation]
        public string Otp { get; set; }

        //[TransIdValidation]
        public string TransId { get; set; }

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

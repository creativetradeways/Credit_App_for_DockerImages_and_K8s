using Credit.Shared.Attributes;
using CREDIT.Integration.Core.Enum;

namespace CREDIT.Auth.Core.Dto.Authentication.Input
{
    public class DeleteAccountInput
    {
        [ClientIdValidation]
        public string ClientId { get; set;}

        public int ProductType { get; set; }

 		public string DeviceId { get; set; }
	}
    public class CompleteDeleteAccountInput
    {
        public SMSMethodEnum? SmsMethod { get; set; }

        [OtpValidation]
        public string OTP { get; set;}
    }
}

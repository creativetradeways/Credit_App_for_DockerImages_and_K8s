using Credit.Shared.Attributes;
using CREDIT.Application.DTO.Dto.Profile.Output;
using CREDIT.Integration.Core.Enum;

namespace CREDIT.Auth.Core.Dto.Authentication.Input
{
    public class EndUpdateUserInfoInput : GetUserInfoOutputDto
	{
        [OtpValidation]
        public string Otp { get; set; }

        public SMSMethodEnum? SmsMethod { get; set; }

        public int  ProductType { get; set; }
    }
}

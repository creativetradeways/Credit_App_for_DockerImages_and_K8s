using Credit.Shared.Attributes;
using System.ComponentModel.DataAnnotations;

namespace CREDIT.Application.DTO.Dto.Funding.Input
{
    public class VerifyOTPInputDto
    {
        [Required(ErrorMessage = "Otp Is Required")]
        [OtpValidation]
        public string Otp { set; get; }


        [Required(ErrorMessage = "ExternalId Is Required")]
        [ExternalIdValidation]
        public string ExternalId { get; set; }


        [ReferenceIdValidation]
        [Required(ErrorMessage = "ReferenceId Is Required")]
        public string ReferenceId { get; set; }
    }

}

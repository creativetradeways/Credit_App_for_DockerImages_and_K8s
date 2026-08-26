using Credit.Shared.Attributes;
using System.ComponentModel.DataAnnotations;

namespace CREDIT.Application.DTO.Dto.Funding.Input
{
    public class SendOtpInputDto
    {
        [Required(ErrorMessage = "ExternalId Is Required")]
        [ExternalIdValidation]
        public string ExternalId { get; set; }


        [Required(ErrorMessage = "ReferenceId Is Required")]
        [ReferenceIdValidation]
        public string ReferenceId { get; set; }
    }

}

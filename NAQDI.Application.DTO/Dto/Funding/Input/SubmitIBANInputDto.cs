using Credit.Shared.Attributes;
using System.ComponentModel.DataAnnotations;

namespace CREDIT.Application.DTO.Dto.Funding.Input
{
    public class SubmitIBANInputDto
    {

        [Required(ErrorMessage = "IBAN Is Required")]
        public string Iban { set; get; }

        [Required(ErrorMessage = "ExternalId Is Required")]
        [ExternalIdValidation]
        public string ExternalId { get; set; }


        [ReferenceIdValidation]
        [Required(ErrorMessage = "ReferenceId Is Required")]
        public string ReferenceId { get; set; }


        [Required(ErrorMessage = "ProviderId Is Required")]
        public int ProviderId { get; set; }
    }
}

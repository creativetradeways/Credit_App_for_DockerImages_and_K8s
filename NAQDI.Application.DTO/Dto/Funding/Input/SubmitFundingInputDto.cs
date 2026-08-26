using Credit.Shared.Attributes;
using System.ComponentModel.DataAnnotations;

namespace CREDIT.Application.DTO.Dto.Funding.Input
{
    public class SubmitFundingInputDto
    {
        [Required(ErrorMessage = "ReferenceId Is Required")]
        [ReferenceIdValidation]
        public string ReferenceId { set; get; }


        [Required(ErrorMessage = "ExternalId Is Required")]
        [ExternalIdValidation]
        public string ExternalId { set; get; }


        [Required(ErrorMessage = "ProviderId Is Required")]
        public int ProviderId { get; set; }

        public bool Disclaimer { set; get; }
    }

}

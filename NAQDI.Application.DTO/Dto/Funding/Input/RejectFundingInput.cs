using Credit.Shared.Attributes;
using System.ComponentModel.DataAnnotations;

namespace CREDIT.Application.DTO.Dto.Funding.Input
{
    public class RejectFundingInput
    {
        [Required(ErrorMessage = "ExternalId Is Required")]
        [ExternalIdValidation]
        public string ExternalId { get; set; }


        [Required(ErrorMessage = "ReferenceId Is Required")]
        [ReferenceIdValidation]
        public string ReferenceId { get; set; }


        [Required(AllowEmptyStrings = false, ErrorMessage = "Client Id Is Required")]
        [ClientIdValidation]
        public string ClientId { set; get; }



        [Required(AllowEmptyStrings = false, ErrorMessage = "Reject Reason Is Required")]
       public string RejectReason { set; get; }
    }

}

using System.ComponentModel.DataAnnotations;

namespace NAQDI.AutoLeasing.Core.Dto.AutoLeasing.Funding.Input
{
    public class SubmitFundingInput
    {
        [Required(ErrorMessage = "ReferenceId Is Required")]
        public string ReferenceId { set; get; }
        [Required(ErrorMessage = "ExternalId Is Required")]
        public string ExternalId { set; get; }
        [Required(ErrorMessage = "ProviderId Is Required")]
        public int ProviderId { get; set; }
    }

}

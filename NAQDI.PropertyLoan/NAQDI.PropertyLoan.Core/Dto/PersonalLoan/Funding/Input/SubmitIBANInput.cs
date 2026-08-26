using System.ComponentModel.DataAnnotations;

namespace NAQDI.Core.Dto.Funding.Input
{
    public class SubmitIbanInput
    {

        [Required(ErrorMessage = "IBAN Is Required")]
        public string Iban { set; get; }

        [Required(ErrorMessage = "ExternalId Is Required")]
        public string ExternalId { get; set; }

        [Required(ErrorMessage = "ReferenceId Is Required")]
        public string ReferenceId { get; set; }
        [Required(ErrorMessage = "ProviderId Is Required")]
        public int ProviderId { get; set; }
    }
}

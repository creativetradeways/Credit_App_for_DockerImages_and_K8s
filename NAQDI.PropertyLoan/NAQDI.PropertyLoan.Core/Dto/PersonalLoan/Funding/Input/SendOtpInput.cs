using System.ComponentModel.DataAnnotations;

namespace NAQDI.Core.Dto.Funding.Input
{
    public class SendOtpInput
    {
        [Required(ErrorMessage = "ExternalId Is Required")]
        public string ExternalId { get; set; }

        [Required(ErrorMessage = "ReferenceId Is Required")]
        public string ReferenceId { get; set; }
    }

}

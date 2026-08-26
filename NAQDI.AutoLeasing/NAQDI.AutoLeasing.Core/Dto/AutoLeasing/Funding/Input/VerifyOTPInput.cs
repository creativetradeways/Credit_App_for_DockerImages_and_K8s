using System.ComponentModel.DataAnnotations;

namespace NAQDI.AutoLeasing.Core.Dto.AutoLeasing.Funding.Input
{
    public class VerifyOtpInput
    {
        [Required(ErrorMessage = "Otp Is Required")]
        public string Otp { set; get; }

        [Required(ErrorMessage = "ExternalId Is Required")]
        public string ExternalId { get; set; }

        [Required(ErrorMessage = "ReferenceId Is Required")]
        public string ReferenceId { get; set; }
    }

}

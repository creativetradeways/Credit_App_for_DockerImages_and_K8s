using System.ComponentModel.DataAnnotations;

namespace NAQDI.AutoLeasing.Core.Dto.AutoLeasing.Inquiry.Input
{
    public class GetInquiryDetailsInput

    {
        [Required(ErrorMessage = "External Id Is Required")]
        public string ExternalId { set; get; }
    }

}

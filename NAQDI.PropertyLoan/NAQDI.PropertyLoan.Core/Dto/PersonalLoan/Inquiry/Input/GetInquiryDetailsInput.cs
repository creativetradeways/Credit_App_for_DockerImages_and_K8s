using System.ComponentModel.DataAnnotations;

namespace NAQDI.Core.Dto.Inquiry.Input
{
    public class GetInquiryDetailsInput

    {
        [Required(ErrorMessage = "External Id Is Required")]
        public string ExternalId { set; get; }
    }

}

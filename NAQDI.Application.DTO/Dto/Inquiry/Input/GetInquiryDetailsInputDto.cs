using Credit.Shared.Attributes;
using System.ComponentModel.DataAnnotations;

namespace CREDIT.Application.DTO.Dto.Inquiry.Input
{
    public class GetInquiryDetailsInputDto

    {
        [Required(ErrorMessage = "External Id Is Required")]
        [ExternalIdValidation]
        public string ExternalId { set; get; }
    }

}

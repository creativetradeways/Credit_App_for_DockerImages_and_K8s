using Credit.Shared.Attributes;
using System.ComponentModel.DataAnnotations;

namespace CREDIT.Application.DTO.Dto.Inquiry.Input
{
    public class InitInquiryInputDto
    {
        [Required(AllowEmptyStrings = false, ErrorMessage = "Client Id Is Required")]
        [ClientIdValidation]
        public string ClientId { set; get; }


        [Required(AllowEmptyStrings = false, ErrorMessage = "Client Birthdate Is Required")]

        [DateOfBirthValidation]
        public string ClientDateOfBirth { set; get; }
        public bool isHijriClientDateOfBirth { get; set; } = false;
    }
}

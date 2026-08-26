using Credit.Shared.Attributes;
using System.ComponentModel.DataAnnotations;

namespace CREDIT.Application.DTO.Dto.Funding.Input
{
    public class CheckoutFundingInputDto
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


        [Required(AllowEmptyStrings = false, ErrorMessage = "Client Birthdate Is Required")]
        [DateOfBirthValidation]
        public string ClientDateOfBirth { set; get; }


		[Required(AllowEmptyStrings = false, ErrorMessage = "Disclaimer Is Required")]
		public bool Disclaimer { set; get; }
    }

}

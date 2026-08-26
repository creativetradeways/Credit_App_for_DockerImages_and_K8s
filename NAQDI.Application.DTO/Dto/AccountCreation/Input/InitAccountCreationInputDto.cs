using System.ComponentModel.DataAnnotations;

namespace CREDIT.Application.DTO.Dto.AccountCreation.Input
{
    public class InitAccountCreationInputDto
	{
        [Required(AllowEmptyStrings = false, ErrorMessage = "Client Id Is Required")]
        [RegularExpression(@"^[1-2]{1}[0-9]{9}$", ErrorMessage = "Client Id not valid")]
        public string ClientId { set; get; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Client Birthdate Is Required")]

        [RegularExpression("(0?[1-9]|1\\d|2\\d|3[01])\\-(0?[1-9]|1[0-2])\\-(13|14|15|16|17|18|19|20)\\d{2}$", ErrorMessage = "Birthdate Format not valid")]

        public string ClientDateOfBirth { set; get; } 

    }
}

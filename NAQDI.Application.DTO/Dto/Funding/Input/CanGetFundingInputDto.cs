using System.ComponentModel.DataAnnotations;

namespace CREDIT.Application.DTO.Dto.Funding.Input
{
    public class CanGetFundingInputDto
    {
        [Required(AllowEmptyStrings = false, ErrorMessage = "Product Id Is Required")]
        public int ProductId { set; get; }
       

        [Required(AllowEmptyStrings = false, ErrorMessage = "ClientId Id Is Required")]
        [RegularExpression(@"^[1-2]{1}[0-9]{9}$", ErrorMessage = "Client Id not valid")]
        public string ClientId { set; get; } 
    }

}

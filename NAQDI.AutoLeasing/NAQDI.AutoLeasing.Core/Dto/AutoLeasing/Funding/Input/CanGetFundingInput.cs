using System.ComponentModel.DataAnnotations;

namespace NAQDI.AutoLeasing.Core.Dto.AutoLeasing.Funding.Input
{
    public class CanGetFundingInput
    {
        [Required(AllowEmptyStrings = false, ErrorMessage = "Product Id Is Required")]
        public int ProductId { set; get; }
        [Required(AllowEmptyStrings = false, ErrorMessage = "ClientId Id Is Required")]

        public string? ClientId { set; get; } 
    }

}

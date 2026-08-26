using NAQDI.Core.Global;
using System.ComponentModel.DataAnnotations;

namespace NAQDI.Core.Dto.Funding.Input
{
    public class GetInitialFundingInput
    {
        [Required(ErrorMessage = "Client Id Is Required")]
        public string ClientId { get; set; }

        [Required(ErrorMessage = "External Id Is Required")]
        public string ExternalId { get; set; }


        [Required(ErrorMessage = "Provider Id Is Required")]
        public long? ProviderId { get; set;  }

        public int? AqarId { get; set; }
    }

    public class GetNafathStatusInput
    {
        [Required(ErrorMessage = "Client Id Is Required")]
        public string ClientId { get; set; } 
    }
}

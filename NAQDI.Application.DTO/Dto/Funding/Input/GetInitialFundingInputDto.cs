using Credit.Shared.Attributes;
using CREDIT.Core.Global;
using System.ComponentModel.DataAnnotations;

namespace CREDIT.Application.DTO.Dto.Funding.Input
{
    public class GetInitialFundingInputDto
    {
        [Required(ErrorMessage = "Client Id Is Required")]
        [ClientIdValidation]
        public string ClientId { get; set; }


        [Required(ErrorMessage = "External Id Is Required")]
        [ExternalIdValidation]
        public string ExternalId { get; set; }


        [Required(ErrorMessage = "Provider Id Is Required")]
        public long? ProviderId { get; set; }

        public long? SelectedVehicleId { get; set; }

        public long? AqarId { get; set; }

    }

}

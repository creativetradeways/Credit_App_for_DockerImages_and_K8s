using System.ComponentModel.DataAnnotations;

namespace NAQDI.AutoLeasing.Core.Dto.AutoLeasing.Funding.Input
{
    public class GetFundingInput
    {
        [Required(ErrorMessage = "ClientId is required")]
        public string ClientId { get; set; }

        [Required(ErrorMessage = "ExternalId is required")]
        public string ExternalId { get; set; }


        [Required(ErrorMessage = "ProviderId is required")]
        public long ProviderId { get; set; }

        public long? SelectedVehicleId { get; set; }
    }
}

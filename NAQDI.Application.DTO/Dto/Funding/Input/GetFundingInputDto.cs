using System.ComponentModel.DataAnnotations;

namespace CREDIT.Application.DTO.Dto.Funding.Input
{
    public class GetFundingInputDto
    {
        [Required(ErrorMessage = "ClientId is required")]
        public string ClientId { get; set; }

        [Required(ErrorMessage = "ExternalId is required")]
        public string ExternalId { get; set; }


        [Required(ErrorMessage = "ProviderId is required")]
        public long ProviderId { get; set; }
        public long? SelectedVehicleId { get; set; }
        public long? AqarId { get; set; }
        public int InitialProviderId { get; set; }
        public string IBAN { get; set; }
    }
}

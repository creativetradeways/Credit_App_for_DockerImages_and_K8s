using Newtonsoft.Json;

namespace CREDIT.Integration.Core.Dto.Integeration.Dakhlee.Input
{
    public class DakhleeEmploymentStatusRequestDTO
    {
        [JsonProperty("customerId")]
        public string CustomerId { get; set; }
    }

    public class DakhleePayslipsRequestDTO
    {
        [JsonProperty("nationalNumber")]
        public string NationalNumber { get; set; }

        [JsonProperty("birthDate")]
        public string BirthDate { get; set; }

        [JsonProperty("dateType")]
        public string DateType { get; set; } = "Gregorian";

        [JsonProperty("requestReason")]
        public string RequestReason { get; set; } = "loan";
    }
}

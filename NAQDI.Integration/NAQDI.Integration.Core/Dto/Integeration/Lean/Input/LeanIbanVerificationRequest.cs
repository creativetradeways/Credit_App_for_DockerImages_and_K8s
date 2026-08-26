using System.Text.Json.Serialization;

namespace CREDIT.Integration.Core.Dto.Integeration.Lean.Input
{
	public class LeanIbanVerificationRequest
	{
		[JsonPropertyName("type")]
		public string Type { get; set; } = "PERSONAL";

		[JsonPropertyName("iban")]
		public string Iban { get; set; }

		[JsonPropertyName("identifications")]
		public List<LeanIdentification> Identifications { get; set; }
        [JsonPropertyName("bankcode")]
        public string? BankCode { get; set; }
    }

	public class LeanIdentification
	{
		[JsonPropertyName("type")]
		public string Type { get; set; } = "national_id";  // e.g., "national_id"

		[JsonPropertyName("value")]
		public string Value { get; set; } // e.g., national ID number
	}
}


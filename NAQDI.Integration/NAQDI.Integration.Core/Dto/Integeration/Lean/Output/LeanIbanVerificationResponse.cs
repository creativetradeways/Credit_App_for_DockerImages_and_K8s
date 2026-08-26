using System.Text.Json.Serialization;

namespace CREDIT.Integration.Core.Dto.Integeration.Lean.Output
{
	public class LeanIbanVerificationResponse
	{
		[JsonPropertyName("status")]
		public string Status { get; set; }

		[JsonPropertyName("results_id")]
		public string ResultsId { get; set; }

		[JsonPropertyName("message")]
		public string Message { get; set; }

		[JsonPropertyName("timestamp")]
		public DateTime Timestamp { get; set; }

		[JsonPropertyName("meta")]
		public string Meta { get; set; }

		[JsonPropertyName("status_detail")]
		public StatusDetail StatusDetail { get; set; }

		[JsonPropertyName("verifications")]
		public Verifications Verifications { get; set; }
	}

	public class StatusDetail
	{
		[JsonPropertyName("granular_status_code")]
		public string GranularStatusCode { get; set; }

		[JsonPropertyName("status_additional_info")]
		public string StatusAdditionalInfo { get; set; }
	}

	public class Verifications
	{
		[JsonPropertyName("iban_ownership_verified")]
		public bool IbanOwnershipVerified { get; set; }

		[JsonPropertyName("swift_code")]
		public string SwiftCode { get; set; }

		[JsonPropertyName("bank_name")]
		public LeanBankName BankName { get; set; }

		[JsonPropertyName("bank_code")]
		public string BankCode { get; set; }

		[JsonPropertyName("account_status")]
		public string AccountStatus { get; set; }

		[JsonPropertyName("account_holder_name")]
		public string AccountHolderName { get; set; }

		[JsonPropertyName("verification_method")]
		public string VerificationMethod { get; set; }
	}

	public class LeanBankName
	{
		[JsonPropertyName("en")] 
		public string English { get; set; }
		[JsonPropertyName("ar")] 
		public string Arabic { get; set; }
	}
}


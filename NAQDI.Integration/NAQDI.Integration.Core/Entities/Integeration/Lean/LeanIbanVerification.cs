using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using CREDIT.Integration.Core.Entities.Base;

namespace CREDIT.Integration.Core.Entities.Integeration.Lean
{
	[Table("LeanIbanVerifications", Schema = "intg")]
	public class LeanIbanVerification : FullAuditEntity
	{
		[Key]
		public int Id { get; set; }

		[Required]
		public string Iban { get; set; }
		public string? IdentificationNumber { get; set; } //nin

	
		public string AccountHolderName { get; set; }

		public bool IbanOwnershipVerified { get; set; }

		
		public string SwiftCode { get; set; }

		
		public string BankCode { get; set; }

		
		public string BankNameAr { get; set; }

		
		public string BankNameEn { get; set; }

		
		public string AccountStatus { get; set; }

	
		public string VerificationMethod { get; set; }
		public DateTime Timestamp { get; set; } = DateTime.UtcNow;
		public string? LeanResultsId { get; set; }
	}
}

using System;

namespace CREDIT.Core.Entities.Dto
{
	public class ContractDTO
    {
		public long Id { get; set; }
		public int ProductTypeId { get; set; }
		public DateTime? ProcessedOn { get; set; }
		public string ExternalId { get; set; }
		public string ReferenceId { get; set; }		
		public DateTime? LoanStartDate { get; set; }
		public DateTime? LoanEndDate { get; set; }
		public decimal AnnualInterest { get; set; }
		public decimal AmountFinancing { get; set; }
		public decimal TotalAmountFinancing { get; set; }
		public decimal MonthlyPayment { get; set; }
		public decimal ProfitRate { get; set; }
		public int FinancePeriod { get; set; }
		public decimal DownPayments { get; set; }
		public decimal FinalPayments { get; set; }
		public DateTime FirstPayment { get; set; }
		public string Email { get; set; }
		public string PhoneNumber { get; set; }
		public string ClientId { get; set; }
		public string FirstNameT { get; set; }
		public string FatherNameT { get; set; }
		public string GrandFatherNameT { get; set; }
		public string FamilyNameT { get; set; }
		public string SexDescEn { get; set; }
		public string DateOfBirth { get; set; }
		public string IdExpirationDate { get; set; }
		public bool IsGovernment { get; set; }		
		public string ProductTypeName { get; set; }

	}
}

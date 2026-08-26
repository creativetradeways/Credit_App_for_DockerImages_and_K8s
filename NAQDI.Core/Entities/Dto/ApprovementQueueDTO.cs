using System;

namespace CREDIT.Core.Entities.Dto
{
	public class ApprovementQueueDTO
	{
		public long Id { get; set; }
		public int ProductTypeId { get; set; }
		public DateTime? ProcessedOn { get; set; }
		public bool IsCancelled { get; set; }
		public DateTime? CancelationDate { get; set; }
		public long FundingResponseId { get; set; }
		public string ExternalId { get; set; }
		public string ReferenceId { get; set; }
		public string QuotationNo { get; set; }
		public DateTime? QuotationExpiryDate { get; set; }
		public decimal MaxLimitOfFinancing { get; set; }
		public decimal AdminFees { get; set; }
		public DateTime? LoanStartDate { get; set; }
		public DateTime? LoanEndDate { get; set; }
		public decimal AnnualInterest { get; set; }
		public decimal AmountFinancing { get; set; }
		public decimal TotalAmountFinancing { get; set; }
		public decimal MonthlyPayment { get; set; }
		public decimal ProfitRate { get; set; }
		public int FinancePeriod { get; set; }
		public bool InterestRateType { get; set; }
		public bool ThereIsAccount { get; set; }
		public bool SalaryAccount { get; set; }
		public bool RequiredOpenAccount { get; set; }
		public string CreditCardDescription { get; set; }
		public string CreditCardFeatures { get; set; }
		public string CreditCardName { get; set; }
		public int? CreditCardsProductTypeId { get; set; }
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
		public string MaritalStatusDescEn { get; set; }
		public string IdIssuePlaceDescEN { get; set; }
		public string IdIssueDate { get; set; }
		public string IdExpirationDate { get; set; }
		public bool IsGovernment { get; set; }
		public decimal? BasicWage { get; set; }
		public decimal? HousingAllowance { get; set; }
		public decimal? OtherAllowance { get; set; }
		public string WorkingMonths { get; set; }
		public string EmploymentStatus { get; set; }
		public string AgencyCode { get; set; }
		public string AgencyName { get; set; }
		public string AccountNumber { get; set; }
		public string BankCode { get; set; }
		public string BankName { get; set; }
		public string EmployeeJobNumber { get; set; }
		public string EmployeeJobTitle { get; set; }
		public string AgencyEmploymentDate { get; set; }
		public decimal PayMonth { get; set; }
		public decimal BasicSalary { get; set; }
		public decimal TotalAllowences { get; set; }
		public decimal TotalDeductions { get; set; }
		public decimal NetSalary { get; set; }
		public string ProductTypeName { get; set; }
		public string? RequestStatus { get; set; }
		public string? UserName { get; set; }

		// Vehicle Leasing specific fields
		public string VehicleModel { get; set; }
		public string VehicleMaker { get; set; }
		public string VehicleSupplier { get; set; }
		public string VehicleColor { get; set; }
		public string VehicleModelYear { get; set; }

		//Property finance specific fields
		public decimal PropertyValue { get; set; }
		public string PropertyType { get; set; }
		public string OwnerNationalId { get; set; }
		public string OwnerPhoneNo { get; set; }
		public string SAQNo { get; set; }
		public string SAQDate { get; set; }
		public string QuotationPdf { get; set; }

		public string? DriverId { get; set; }
		public string? DriverDOB { get; set; }

		public string? PersonalLoanPurpose { get; set; } = null;
        public string? PropertyLoanPurpose { get; set; } = null;


    }
}

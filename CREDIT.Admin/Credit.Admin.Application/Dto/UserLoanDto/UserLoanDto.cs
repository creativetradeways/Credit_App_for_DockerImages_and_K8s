using System;
namespace NQDI.Admin.Application.Dto
{
	public class UserLoanDto : EntityDto
	{
		public string UserId { get; set; }
		public string UserName { get; set; }
		public long ProviderId { get; set; }
		public string ProviderName { get; set; }
		public decimal LoanAmount { get; set; }
		public decimal Commission { get; set; }
		public bool IsAmountTransfered { get; set; }
		public DateTime AmountTransferedDate { get; set; }
		public bool IsCommissionTransfered { get; set; }
		public DateTime CommissionTransferedDate { get; set; }
		public int ProductTypeId { get; set; }
		public string QuotationNo { get; set; }
		public decimal TransferAmount { get; set; }
		public virtual ProviderDto Provider { get; set; }
		public virtual NaqdiUserDto User { get; set; }
	}
}

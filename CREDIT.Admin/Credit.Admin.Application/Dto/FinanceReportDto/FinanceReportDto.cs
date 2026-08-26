using System;
namespace NQDI.Admin.Application.Dto
{
	public class FinanceReportDto : EntityDto
	{
		public long Id { get; set; }
		public DateTime LoanIssueDate { get; set; }
		public string FinanceInvoice { get; set; }
		public string LoanReferenceId { get; set; }
		public long FinanceProviderId { get; set; }
		public string FinanceProviderName { get; set; }
		public decimal? Commission { get; set; }
		public string Request { get; set; }
		public string Response { get; set; }
	}
}

using System;
namespace NQDI.Admin.Core.IDto
{
	public interface IFinanceReportPagingInputDto : IPagingInputDto
	{
		public int? FinanceProvider { get; set; }
		public DateTime? FromDate { get; set; }
		public DateTime? ToDate { get; set; }
	}
}

using System;
namespace NQDI.Admin.Core.IDto
{
	public interface IFinancePagingInputDto : IPagingInputDto
	{
		public int? Status { get; set; }
		public int? FinanceProvider { get; set; }
		public DateTime? FromDate { get; set; }
		public DateTime? ToDate { get; set; }
	}
}

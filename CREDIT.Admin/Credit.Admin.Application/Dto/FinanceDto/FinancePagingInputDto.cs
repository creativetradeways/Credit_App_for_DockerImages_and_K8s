using NQDI.Admin.Core.IDto;
using System;

namespace NQDI.Admin.Application.Dto.Notification
{
	public class FinancePagingInputDto : PagingInputDto, IFinancePagingInputDto
	{
		public int? Status { get; set; }
		public int? FinanceProvider { get; set; }
		public DateTime? FromDate { get; set; }
		public DateTime? ToDate { get; set; }
	}
}

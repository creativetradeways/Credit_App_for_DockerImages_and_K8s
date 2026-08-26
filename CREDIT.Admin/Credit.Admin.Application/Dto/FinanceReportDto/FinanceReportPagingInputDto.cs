using NQDI.Admin.Core.IDto;
using System;

namespace NQDI.Admin.Application.Dto.Notification
{
	public class FinanceReportPagingInputDto : PagingInputDto, IFinanceReportPagingInputDto
	{
		public int? FinanceProvider { get; set; }
		public DateTime? FromDate { get; set; }
		public DateTime? ToDate { get; set; }
	}
}

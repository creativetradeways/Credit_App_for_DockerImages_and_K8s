using System;
namespace NQDI.Admin.Application.Dto.Notification
{
	public class ErrorLogPagingInputDto : PagingInputDto
	{
		public DateTime? FromDate { get; set; }
		public DateTime? ToDate { get; set; }
	}
}

using NQDI.Admin.Application.Enums;
using System;

namespace NQDI.Admin.Application.Dto.Notification
{
	public class ServiceProviderLogPagingInputDto : PagingInputDto
	{
		public ErrorCodes? ErrorCode { get; set; }
		public serviceEnum? serviceNum { get; set; } = null;
		public DateTime? FromDate { get; set; }
		public DateTime? ToDate { get; set; }
		public string Filter { get; set; }
	}
}

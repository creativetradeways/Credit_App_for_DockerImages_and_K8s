using NQDI.Admin.Application.Enums;
using System;

namespace NQDI.Admin.Application.Dto.Notification
{
	public class FinanceProviderLogPagingInputDto : PagingInputDto
	{
		public ErrorCodes? ErrorCode { get; set; }
        public FinanceProvidersEnum? ProviderId { get; set; } 
		public DateTime? FromDate { get; set; }
		public DateTime? ToDate { get; set; }
		public string? Filter { get; set; }
	}
}

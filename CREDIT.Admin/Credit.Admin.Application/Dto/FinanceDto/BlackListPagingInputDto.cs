using NQDI.Admin.Core.IDto;
using System;

namespace NQDI.Admin.Application.Dto.Notification
{
	public class BlackListPagingInputDto : PagingInputDto, IBlackListPagingInputDto
	{
		public DateTime? FromDate { get; set; }
		public DateTime? ToDate { get; set; }
		public string ClientId { get; set; }
		public string ReferenceId { get; set; }
		public bool? IsTheUserOnBlacklist { get; set; }
	}
}

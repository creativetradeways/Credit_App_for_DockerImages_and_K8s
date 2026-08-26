using System;
namespace NQDI.Admin.Core.IDto
{
	public interface IBlackListPagingInputDto : IPagingInputDto
	{
		public string ClientId { get; set; }
		public DateTime? ToDate { get; set; }
		public DateTime? FromDate { get; set; }
		public string ReferenceId { get; set; }
		public bool? IsTheUserOnBlacklist { get; set; }
	}
}

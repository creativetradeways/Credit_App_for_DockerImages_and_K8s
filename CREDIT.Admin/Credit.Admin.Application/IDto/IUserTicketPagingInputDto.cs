using CREDIT.Auth.Core.Enum;


namespace NQDI.Admin.Core.IDto
{
	public interface IUserTicketPagingInputDto : IPagingInputDto
	{
		public string Phone { get; set; }
		public string Email { get; set; }
		public TicketStatusEnum? Status { get; set; }
	}
}

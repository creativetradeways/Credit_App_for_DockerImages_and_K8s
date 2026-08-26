using CREDIT.Auth.Core.Enum;
using NQDI.Admin.Core.IDto;
using IPagingInputDto = CREDIT.Auth.Core.Dto.IDto.IPagingInputDto;


namespace NQDI.Admin.Application.Dto.Notification
{
	public class UserTicketPagingInputDto : PagingInputDto, IUserTicketPagingInputDto, IPagingInputDto
	{
		public string Phone { get; set; }
		public string Email { get; set; }
		public TicketStatusEnum? Status { get; set; }
	}
}

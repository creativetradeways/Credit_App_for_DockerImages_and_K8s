using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Credit.Admin.Application.IDto.UserTicket;
using CREDIT.Auth.Core.Dto.Tickets;
using CREDIT.Auth.Core.Entities.Tickets;
using CREDIT.Core.Enum;
using NQDI.Admin.Application.Dto;
using NQDI.Admin.Application.Dto.Notification;
using NQDI.Admin.Application.Enums;
using NQDI.Admin.Core.IDto.Notification;

namespace NQDI.Admin.Application.Services.Interfaces
{
	public interface ITicketService
	{
		Task<PagingUserTicketResultDto<GetAllUserTicketsForAdminOutputDto>> GetAllUserTicketsForAdmin(UserTicketPagingInputDto pagingInputDto, CancellationToken token);
		Task<List<GenericEnums>> GetDepartmentsList(CancellationToken token);
		Task<List<GenericEnums>> GetAvailableAssigneesList(CancellationToken token);
		Task<UserTicketDto> GetTicketById(int ticketId, CancellationToken token);
		Task<List<GenericEnums>> GetTicketStatusEnum(CancellationToken token);
		Task<UserTicketDto> ChangeAssigneeAndStatus(int ticketId, string newAssigneeId, CancellationToken token);
		Task<bool> AddNewTicketByAdmin(int ticketTypeId, int ticketPriorityId, int productTypeId, int assignedDepartmentId, string userDescription, string TicketRequesterIqama, string TicketRequesterName, string TicketRequesterEmail, string TicketRequesterContact, CancellationToken token);
		Task<bool> AddTicketComment(string commentInput, int ticketID, CancellationToken token);
		Task<List<UserTicketCommentDto>> GetTicketComment(int ticketId, CancellationToken token);
		Task<byte[]> ExportAll(ExportUserTicketsInputDto pagingInputDto, CancellationToken token);
		Task<UserTicketDto> CreateTicket(UserTicketDto ticket, CancellationToken token);
        Task<bool> CloseTicket(int ticketId, CancellationToken token);
    }
}

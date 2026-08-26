
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Auth.Core.Dto.Tickets;
using CREDIT.Auth.Core.Entities.Identity;
using CREDIT.Auth.Core.Entities.Tickets;
using CREDIT.Auth.Core.Enum;
using CREDIT.Auth.Core.Repositories.Base;
using CREDIT.Core.Enum;




namespace CREDIT.Auth.Core.Repositories.Ticket
{
    public interface IUserTicketRepository : IRepository<UserTicket>
    {
        Task<IList<UserTicket>> GetAllUserTickets(string userId, CancellationToken token);
        Task<UserTicket> GetUserTicketsByID(int ticketId, CancellationToken token);
        Task<List<GetAllUserTicketsForAdminOutputDto>> GetAllUserTicketsForAdmin(CancellationToken token);
        Task<ApplicationUser<string>> GetDepartmentManager(int departmentId, CancellationToken token);
        Task<ApplicationUser<string>> GetAnyUserOfDepartment(int departmentId, CancellationToken token);
        Task<IList<GenericEnums>> GetAvailableAssigneesList(CancellationToken token);
        Task<bool> IsUserDepartmentManager(string userId, CancellationToken token);
        Task<UserTicket> ChangeAssigneeAndStatus(int ticketId, string newAssigneeId, CancellationToken token);
        Task<int?> GetUserDepartmentID(CancellationToken token);
        Task<string> GetUserEmail(string userId, bool IsTktResolved, CancellationToken token);
        Task<List<UserRoleEnum>> GetCurrentUserRolesAsync(CancellationToken token);
        Task<TicketRequesterOutputDto> IsTicketRequesterRegisteredUser(string ticketRequesterIqama, string ticketRequesterEmail, string ticketRequesterContact, CancellationToken token);
        Task<UserTicket> CloseTicket(int ticketId , CancellationToken token);
    }


}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Auth.Core.Dto.Tickets;
using CREDIT.Auth.Core.Entities.Identity;
using CREDIT.Auth.Core.Entities.Tickets;
using CREDIT.Auth.Core.Enum;
using CREDIT.Core.Enum;
using CREDIT.Auth.Core.Permissions;
using CREDIT.Auth.Core.Repositories.Ticket;
using CREDIT.Auth.Infrastructure.Data;
using CREDIT.Auth.Infrastructure.Identity;
using CREDIT.Auth.Infrastructure.Repositories.Base;
using CREDIT.Core.Global;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using static System.Net.WebRequestMethods;



namespace CREDIT.Auth.Infrastructure.Repositories.Ticket
{
    public class UserTicketRepository : Repository<UserTicket>, IUserTicketRepository
    {
        private readonly DbSet<UserTicket> _dbSet;
        private readonly GlobalInfo _globalInfo;
        private readonly ApplicationUserManager _applicationUserManager;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public UserTicketRepository(NAQDIAuthContext econtext, GlobalInfo globalInfo, ApplicationUserManager applicationUserManager, IHttpContextAccessor httpContextAccessor) : base(econtext) //,NaqdiContext naqdiContext
        {
            _dbSet = context.Set<UserTicket>();
            this._globalInfo = globalInfo;
            this._applicationUserManager = applicationUserManager;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<IList<UserTicket>> GetAllUserTickets(string userId, CancellationToken token)
        {
            var userTikets = context.UserTickets.Where(x => x.CreateUser == userId);

            if (userTikets.Any())
                return await userTikets.ToListAsync(token);
            else
                return null;
        }
        public async Task<UserTicket> GetUserTicketsByID(int ticketId, CancellationToken token)
        {
            var userTicket = await context.UserTickets.Include(x => x.TicketStatus)
                                    .FirstOrDefaultAsync(x => x.Id == ticketId);

            return userTicket;
        }

        public async Task<int?> GetUserDepartmentID(CancellationToken token)
        {
            var departmentId = await context.Users
                               .Where(u => u.Id == _globalInfo.UserId)
                               .Select(u => (int?)u.DepartmentId)
                               .FirstOrDefaultAsync(token);

            if (departmentId == null)
                throw new AppException("Logged-in user not found.");

            return departmentId;
        }

        public async Task<List<GetAllUserTicketsForAdminOutputDto>> GetAllUserTicketsForAdmin(CancellationToken token)
        {

            var userData = await context.Users.Where(u => u.Id == _globalInfo.UserId)
            .Select(u => new
            {
                u.Id,
                u.DepartmentId
            })
            .FirstOrDefaultAsync(token);

            if (userData == null)
                throw new AppException("Logged-in user not found.");

            IQueryable<UserTicket> ticketsQuery = context.UserTickets
                .Include(t => t.TktCreateByUser)
                .Include(t => t.TicketType)
                .Include(t => t.TicketStatus)
                .Include(t => t.TicketPriority)
                .Include(t => t.TicketSource)
                .Include(t => t.AssignedDepartment)
                .Include(t => t.AssignedManager)
                .Include(t => t.AssignedUser);

            var userRoles = await GetCurrentUserRolesAsync(token);
            var canClose = userRoles.Any(r => TicketRolePermissions.CloseRoles.Contains(r));

            var isManager = await IsUserDepartmentManager(_globalInfo.UserId, token);

            if (canClose) // CustomerCare department or Administrator
            {
                //Show all Tickets to Admin and Customer care
            }
            else if (isManager)
            {
                ticketsQuery = ticketsQuery.Where(t => t.AssignedDepartmentId == userData.DepartmentId);
            }
            else
            {
                ticketsQuery = ticketsQuery.Where(t => t.AssignedUserId == _globalInfo.UserId);
            }

            var tickets = await ticketsQuery.ToListAsync(token);

            var ticketDtos = tickets.Select(t => new GetAllUserTicketsForAdminOutputDto
            {
                Id = t?.Id ?? 0,
                TicketNumber = t?.TicketNumber ?? "",
                ProductType = Enum.IsDefined(typeof(CREDIT.Core.Enum.ProductTypeEnum), t.ProductTypeId) ?
                CREDIT.Infrastructure.Resources.ResourcesHepler.GetMessage(((CREDIT.Core.Enum.ProductTypeEnum)t.ProductTypeId).ToString()) : string.Empty,

                TktCreateByClientId = t?.TktCreateByUser?.ClientId ?? "",
                TktCreateByName = t?.TktCreateByUser?.Name ?? t?.TktCreateByUser?.UserName ?? "",
                TktCreateByEmail = t?.TktCreateByUser?.Email ?? "",
                TktCreateByPhoneNumber = t?.TktCreateByUser?.PhoneNumber ?? "",

                TicketRequesterClientId = t?.TicketRequesterClientId ?? t?.TktCreateByUser?.ClientId ?? "",
                TicketRequesterName = t?.TicketRequesterName ?? t?.TktCreateByUser?.Name ?? t?.TktCreateByUser?.UserName ?? "",
                TicketRequesterEmail = t?.TicketRequesterEmail ?? t?.TktCreateByUser?.Email ?? "",
                TicketRequesterPhoneNumber = t?.TicketRequesterPhoneNumber ?? t?.TktCreateByUser?.PhoneNumber ?? "",

                TicketType = t?.TicketType?.NameEn ?? "",
                TicketDetails = t?.Details ?? "",
                DateSubmitted = t.CreateDate,
                UserDescription = t?.UserDescription ?? "",
                TicketStatusId = t?.TicketStatusId ?? 0,
                TicketStatus = t?.TicketStatus?.NameEn ?? "",
                TicketPriority = t?.TicketPriority?.NameEn ?? "",
                TicketSource = t?.TicketSource?.NameEn ?? "",
                AssignedDepartmentId = t?.AssignedDepartmentId ?? 0,
                AssignedDepartment = t?.AssignedDepartment?.NameEn ?? "",
                AssignedManager = t?.AssignedManager?.Name ?? t?.AssignedManager?.UserName ?? "",
                AssignedUser = t?.AssignedUser?.Name ?? t?.AssignedUser?.UserName ?? "",
                canResolve = isManager,
                canClose = canClose
            }).ToList();

            return ticketDtos;
        }

        public async Task<ApplicationUser<string>> GetDepartmentManager(int departmentId, CancellationToken token)
        {
            var manager = await context.Users
            .Where(u => u.DepartmentId == departmentId && !u.IsBlocked)
            .Join(
                context.UserRoles,
                u => u.Id,
                ur => ur.UserId,
                (u, ur) => new { User = u, RoleId = ur.RoleId }
            )
            .Join(
                context.Roles,
                ur => ur.RoleId,
                r => r.Id,
                (ur, r) => new { ur.User, Role = r }
            )
            .Where(x => x.Role.IsAdmin == true)
            .Select(x => x.User)
            .FirstOrDefaultAsync(token);

            return manager;
        }

        public async Task<ApplicationUser<string>> GetAnyUserOfDepartment(int departmentId, CancellationToken token)
        {
            var depUser = await context.Users
           .Where(u => u.DepartmentId == departmentId && !u.IsBlocked)
           .Join(
               context.UserRoles,
               u => u.Id,
               ur => ur.UserId,
               (u, ur) => new { User = u, RoleId = ur.RoleId }
           )
           .Join(
               context.Roles,
               ur => ur.RoleId,
               r => r.Id,
               (ur, r) => new { ur.User, Role = r }
           )
           .Select(x => x.User)
           .FirstOrDefaultAsync(token);

            return depUser;
        }

        public async Task<bool> IsUserDepartmentManager(string userId, CancellationToken token)
        {
            var isDepManager = await context.UserRoles
                .Join(context.Roles,
                      ur => ur.RoleId,
                      r => r.Id,
                      (ur, r) => new { ur.UserId, r.IsAdmin })
                .AnyAsync(x => x.UserId == userId && x.IsAdmin == true, token);

            return isDepManager;
        }


        public async Task<IList<GenericEnums>> GetAvailableAssigneesList(CancellationToken token)
        {
            // Get logged-in user
            var loggedInUser = await context.Users
                .FirstOrDefaultAsync(u => u.Id == _globalInfo.UserId, token);

            if (loggedInUser == null)
                throw new AppException("Logged-in user not found.");


            var userRoles = await GetCurrentUserRolesAsync(token);
            if (userRoles.Any(r => TicketRolePermissions.CreateRoles.Contains(r)))
            {
                return await context.Departments
                    .Select(d => new GenericEnums
                    {
                        Id = d.Id.ToString(),
                        Value = d.NameEn
                    })
                    .ToListAsync(token);
            }

            var isAdmin = await IsUserDepartmentManager(_globalInfo.UserId, token);
            if (isAdmin)
            {
                // Return all users in the department
                var users = await context.Users
                    .Where(u => u.DepartmentId == loggedInUser.DepartmentId && u.Id != loggedInUser.Id && u.IsBlocked == false)
                    .Select(u => new GenericEnums
                    {
                        Id = u.Id,
                        Value = u.UserName
                    })
                    .ToListAsync(token);

                return users;
            }

            var managerUser = await GetDepartmentManager((int)loggedInUser.DepartmentId, token);
            if (managerUser != null)
            {
                return new List<GenericEnums>
                    {
                        new GenericEnums { Id = managerUser.Id, Value = managerUser.UserName }
                    };
            }

            return new List<GenericEnums>();
        }

        public async Task<UserTicket> ChangeAssigneeAndStatus(int ticketId, string newAssigneeId, CancellationToken token)
        {
            var ticket = await this.GetUserTicketsByID(ticketId, token);
            if (ticket == null)
                return null;

            var loggedInUser = await context.Users.FirstOrDefaultAsync(u => u.Id == _globalInfo.UserId, token);

            if (ticket.TicketStatusId == (int)TicketStatusEnum.Opened)
            {
                var depManager = await this.GetDepartmentManager(Convert.ToInt32(newAssigneeId), token);
                if (depManager != null)
                {
                    ticket.SetAssignedManager(depManager?.Id);
                }
                else
                {
                    var depUser = await this.GetAnyUserOfDepartment(Convert.ToInt32(newAssigneeId), token);
                    if (depUser == null)
                        throw new AppException("Manager or any user associated with the selected department could not be found.");

                    ticket.SetAssignedUser(depUser?.Id);
                }

                ticket.SetAssignedDepartment(Convert.ToInt32(newAssigneeId));
                ticket.SetTicketStatus((int)TicketStatusEnum.Assigned);
                ticket.UpdateDate = DateTime.UtcNow;
                ticket.UpdateUser = _globalInfo.UserId;
                return ticket;
            }

            else if (ticket.TicketStatusId == (int)TicketStatusEnum.PendingReview)
            {
                ticket.SetTicketStatus((int)TicketStatusEnum.Resolved);
                ticket.UpdateDate = DateTime.UtcNow;
                ticket.UpdateUser = _globalInfo.UserId;
                return ticket;
            }
            else if (ticket.TicketStatusId == (int)TicketStatusEnum.Resolved)
            {
                ticket.SetTicketStatus((int)TicketStatusEnum.Closed);
                ticket.UpdateDate = DateTime.UtcNow;
                ticket.UpdateUser = _globalInfo.UserId;
                return ticket;
            }

            else if (ticket.TicketStatusId == (int)TicketStatusEnum.Assigned || ticket.TicketStatusId == (int)TicketStatusEnum.InProgress)
            {
                var userRoles = await GetCurrentUserRolesAsync(token);
                if (userRoles.Any(r => TicketRolePermissions.CreateRoles.Contains(r))) //Customer care/Admin want to change assignee (Department) only
                {
                    var depManager = await this.GetDepartmentManager(Convert.ToInt32(newAssigneeId), token);
                    if (depManager != null)
                    {
                        ticket.SetTicketStatus((int)TicketStatusEnum.Assigned);
                        ticket.SetAssignedManager(depManager?.Id);
                        ticket.SetAssignedUser(null);
                    }
                    else
                    {
                        var depUser = await this.GetAnyUserOfDepartment(Convert.ToInt32(newAssigneeId), token);
                        if (depUser == null)
                            throw new AppException("Manager or any user associated with the selected department could not be found.");

                        ticket.SetTicketStatus((int)TicketStatusEnum.InProgress);
                        ticket.SetAssignedManager(null);
                        ticket.SetAssignedUser(depUser?.Id);
                    }

                    ticket.SetAssignedDepartment(Convert.ToInt32(newAssigneeId));
                }
                else
                {
                    var isManager = await this.IsUserDepartmentManager(_globalInfo.UserId, token);
                    if (isManager == false) //Normal User
                    {
                        ticket.SetTicketStatus((int)TicketStatusEnum.PendingReview);
                        ticket.UpdateDate = DateTime.UtcNow;
                        ticket.UpdateUser = _globalInfo.UserId;
                    }
                    else                   //Manager
                    {
                        ticket.SetAssignedUser(newAssigneeId);
                        ticket.SetTicketStatus((int)TicketStatusEnum.InProgress);
                        ticket.UpdateDate = DateTime.UtcNow;
                        ticket.UpdateUser = _globalInfo.UserId;
                    }
                }

                return ticket;
            }

            return null;

        }

        public async Task<UserTicket> CloseTicket(int ticketId, CancellationToken token)
        {
            var ticket = await this.GetUserTicketsByID(ticketId, token);
            if (ticket == null)
                return null;

            ticket.SetTicketStatus((int)TicketStatusEnum.Closed);
            ticket.TicketStatus = await context.UserTicketStatus.FirstAsync(s => s.Id == (int)TicketStatusEnum.Closed, token);
            ticket.UpdateDate = DateTime.UtcNow;
            ticket.UpdateUser = _globalInfo.UserId;

            return ticket;
        }
        public async Task<string> GetUserEmail(string userId, bool IsTktResolved, CancellationToken token)
        {
            if (IsTktResolved)
            {
                // Try to find Manager in the Customer Support Department first
                var adminOrFirstUser = await context.Users
                    .Where(u => u.DepartmentId == (int)DepartmentEnum.CustomerServiceDepartment && !u.IsBlocked)
                    .Join(
                        context.UserRoles,
                        u => u.Id,
                        ur => ur.UserId,
                        (u, ur) => new { User = u, RoleId = ur.RoleId }
                    )
                    .Join(
                        context.Roles,
                        ur => ur.RoleId,
                        r => r.Id,
                        (ur, r) => new { ur.User, Role = r }
                    )
                    .OrderByDescending(x => x.Role.IsAdmin) // Manager first
                    .Select(x => x.User)
                    .FirstOrDefaultAsync(token);

                return adminOrFirstUser?.Email ?? string.Empty;
            }
            else
            {
                // Return email for the specific userId
                var user = await context.Users
                    .Where(u => u.Id == userId)
                    .Select(u => new { u.Email })
                    .FirstOrDefaultAsync(token);

                return user?.Email ?? string.Empty;
            }
        }

        public Task<List<UserRoleEnum>> GetCurrentUserRolesAsync(CancellationToken token)
        {
            var roleIds = _httpContextAccessor.HttpContext.User.Claims
                .Where(c => c.Type == "RoleIds")
                .SelectMany(c => c.Value.Split(','))
                .ToList();

            // Convert RoleIds to UserRoleEnum safely
            var userRoles = roleIds
                .Select(id => int.TryParse(id, out var rid) ? (UserRoleEnum?)rid : null)
                .OfType<UserRoleEnum>()
                .Where(r => Enum.IsDefined(typeof(UserRoleEnum), r))
                .ToList();

            // Return as Task for async pattern
            return Task.FromResult(userRoles);
        }

        public async Task<TicketRequesterOutputDto> IsTicketRequesterRegisteredUser(string ticketRequesterId, string ticketRequesterEmail, string ticketRequesterPhoneNo, CancellationToken token)
        {
            if (string.IsNullOrWhiteSpace(ticketRequesterId) && string.IsNullOrWhiteSpace(ticketRequesterEmail) && string.IsNullOrWhiteSpace(ticketRequesterPhoneNo))
            {
                return null;
            }

            IQueryable<ApplicationUser<string>> query = context.Users;

            if (!string.IsNullOrWhiteSpace(ticketRequesterId))
                query = query.Where(u => u.ClientId == ticketRequesterId);
            else if (!string.IsNullOrWhiteSpace(ticketRequesterEmail))
                query = query.Where(u => u.Email == ticketRequesterEmail);
            else if (!string.IsNullOrWhiteSpace(ticketRequesterPhoneNo))
                query = query.Where(u => u.PhoneNumber == ticketRequesterPhoneNo);

            return await query.Select(u => new TicketRequesterOutputDto
            {
                ClientId = u.ClientId,
                Name = u.Name,
                Email = u.Email,
                PhoneNumber = u.PhoneNumber
            })
                .FirstOrDefaultAsync(token);
        }

    }
}

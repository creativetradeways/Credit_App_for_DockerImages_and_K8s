using CREDIT.Auth.Core.Entities;
using CREDIT.Auth.Core.Entities.Complains; 
using CREDIT.Auth.Core.Entities.Profile;
using CREDIT.Auth.Core.Entities.Tickets;
using CREDIT.Auth.Core.Repositories;
using CREDIT.Auth.Core.Repositories.Base;
using CREDIT.Auth.Core.Repositories.Complain;
using CREDIT.Auth.Core.Repositories.Departments;
using CREDIT.Auth.Core.Repositories.Notification;
using CREDIT.Auth.Core.Repositories.Ticket;
using CREDIT.Auth.Core.Repositories.User;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Auth.Core.UnitOfWork
{
    public interface IUnitOfWork
    {
        IUserOTPRepository UserOTP { get; }
        IUserSessionRepository UserSession { get; }
        INotificationRepository Notification { get; }
        IUserPasswordRepository UserPassword { get; }
        IRepository<Complain> Complain { get; }
        IUserTicketRepository UserTickets { get; }
        IDepartmentRepository UserDepartments { get; }
        IFinanceUserRepository FinanceUser { get; }
        public IUserTicketCommentRepository UserTicketComment { get; }
        public IComplainCommentRepository ComplainComment { get; }
        public IRepository<TicketType> ticketType { get; }
        public IRepository<Device> Device { get; }
        Task<int> CompleteAsync(CancellationToken token);

        void BeginTran();

        void CommitTran();

        void RollbackTran();

        object GetRepositoryByName(string name);
    }
}

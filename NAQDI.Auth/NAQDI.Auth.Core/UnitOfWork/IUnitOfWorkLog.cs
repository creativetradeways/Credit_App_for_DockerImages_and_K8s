using System.Threading;
using System.Threading.Tasks;
using CREDIT.Auth.Core.Entities.Logging;
using CREDIT.Auth.Core.Repositories.Base;

namespace CREDIT.Auth.Core.UnitOfWork
{
    public interface IUnitOfWorkLog
    {
         IRepositoryLog<UserLog> UserLog { get; }
         IRepositoryLog<AuthenticateLog> AuthenticateLog { get; }
         IRepositoryLog<FileLog> FileLog { get; }
         IRepositoryLog<NotificationLog> NotificationLog { get; }
         IRepositoryLog<TicketLog> TicketLog { get; }
         IRepositoryLog<CaptchaLog> CaptchaLog { get; }

        void BeginTran();
        Task<int> CompleteAsync(CancellationToken token);
        void CommitTran();
        object GetRepositoryByName(string name);
    }
}

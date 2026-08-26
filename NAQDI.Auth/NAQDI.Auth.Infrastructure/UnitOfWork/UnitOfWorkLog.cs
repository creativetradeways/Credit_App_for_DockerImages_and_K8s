using System;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Auth.Core.Entities.Logging;
using CREDIT.Auth.Core.Repositories.Base;
using CREDIT.Auth.Core.UnitOfWork;
using CREDIT.Auth.Infrastructure.Data;

namespace CREDIT.Auth.Infrastructure.UnitOfWork
{
    public class UnitOfWorkLog : IUnitOfWorkLog
    {
        private readonly NAQDIAuthLogContext context;
        public IRepositoryLog<UserLog> UserLog { get; }
        public IRepositoryLog<AuthenticateLog> AuthenticateLog { get; }
        public IRepositoryLog<FileLog> FileLog { get; }
        public IRepositoryLog<NotificationLog> NotificationLog { get; }   
        public IRepositoryLog<CaptchaLog> CaptchaLog { get; }
        public IRepositoryLog<TicketLog> TicketLog { get; }

        public UnitOfWorkLog(NAQDIAuthLogContext _context
            , IRepositoryLog<UserLog> userLog
            , IRepositoryLog<AuthenticateLog> authenticateLog
            , IRepositoryLog<FileLog> FileLog
            , IRepositoryLog<NotificationLog> NotificationLog  
            , IRepositoryLog<TicketLog>  ticketLog 
            , IRepositoryLog<CaptchaLog> CaptchaLog
            )
        {
            context = _context;

            UserLog = userLog;
            AuthenticateLog = authenticateLog;
            this.FileLog = FileLog;
            this.NotificationLog = NotificationLog;    
            this.TicketLog = ticketLog;
            this.CaptchaLog = CaptchaLog;
        }

        public void BeginTran()
        {
            context.Database.BeginTransaction();
            
        }


        public async Task<int> CompleteAsync(CancellationToken token)
        {
            return await context.SaveChangesAsync(token);
        }

        public void CommitTran()
        {
            context.Database.CommitTransaction();
        }

        public object GetRepositoryByName(string name)
        {
            Type type = GetType();
            PropertyInfo info = type.GetProperty(name);
            if (info == null)
                throw new Exception(String.Format(
                  "A property called {0} can't be accessed for type {1}.",
                  name, type.FullName));

            var value = info.GetValue(this, null);

            // value = Convert.ChangeType(value, type);

            return value;
        }


    }
}

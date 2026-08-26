using CREDIT.Auth.Core.Dto.User;
using CREDIT.Auth.Core.Entities;
using CREDIT.Auth.Core.Entities.Complains;
using CREDIT.Auth.Core.Entities.Integeration;
using CREDIT.Auth.Core.Entities.Logging;
using CREDIT.Auth.Core.Entities.Profile;
using CREDIT.Auth.Core.Entities.Tickets;
using CREDIT.Auth.Core.Entities.User;
using CREDIT.Auth.Core.Enum;
using CREDIT.Auth.Core.Global;
using CREDIT.Auth.Core.Repositories;
using CREDIT.Auth.Core.Repositories.Base;
using CREDIT.Auth.Core.Repositories.Complain;
using CREDIT.Auth.Core.Repositories.Departments;
using CREDIT.Auth.Core.Repositories.Notification;
using CREDIT.Auth.Core.Repositories.SMS;
using CREDIT.Auth.Core.Repositories.Ticket;
using CREDIT.Auth.Core.Repositories.User;
using CREDIT.Auth.Core.UnitOfWork;
using CREDIT.Auth.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Auth.Infrastructure.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly NAQDIAuthContext context;

        public INotificationRepository Notification { get; }
        public IUserSessionRepository UserSession { get; }
        public IUserOTPRepository UserOTP { get; }
        public ISmsProviderSettingsRepository SmsPRoviderSettings { get; }
        public IUserPasswordRepository UserPassword { get; }
        public IRepository<Complain> Complain { get; }
       // public IRepository<ComplainComment> ComplainComment { get; }
        public IUserTicketRepository UserTickets { get; }
        public IUserTicketCommentRepository UserTicketComment { get; }
        public IComplainCommentRepository ComplainComment { get; }
        public IRepository<TicketType> ticketType { get; }
        public IDepartmentRepository UserDepartments { get; }
        public IRepository<Device> Device { get; } 
        public IFinanceUserRepository FinanceUser { get; } 
        public UnitOfWork(NAQDIAuthContext _context
            , INotificationRepository Notification
            , IUserOTPRepository userOTP
            , IUserSessionRepository userSession
            , ISmsProviderSettingsRepository SmsPRoviderSettings
            , IUserPasswordRepository UserPassword
            , IRepository<Complain> complain
            , IUserTicketRepository userTicket
            , IRepository<TicketType> ticketType
            , IRepository<Device> Device
            , IUserTicketCommentRepository UserTicketComment
            , IComplainCommentRepository ComplainComment
            , IDepartmentRepository userDepartments
            , IFinanceUserRepository FinanceUser)
        {            
            context = _context;
            this.Notification = Notification;
            this.UserOTP = userOTP;
            this.UserSession = userSession;
            this.SmsPRoviderSettings = SmsPRoviderSettings;            
            this.UserPassword = UserPassword;
            this.Complain = complain;
            this.UserTickets = userTicket;
            this.ticketType = ticketType;
            this.Device = Device;
            this.UserTicketComment = UserTicketComment;
            this.ComplainComment= ComplainComment;
            this.UserDepartments = userDepartments;
            this.FinanceUser= FinanceUser;
        }

        public async Task<int> CompleteAsync(CancellationToken token)
        {
            try
            {
                return await context.SaveChangesAsync(token);
            }
            catch (Exception ex)
            {
                RollbackTran();
                Serilog.Log.Error(ex, ex.ToString());

                throw ex;
            }

        }

        public object GetRepositoryByName(string name)
        {
            Type type = GetType();
            PropertyInfo info = type.GetProperty(name);
            if (info == null)
                throw new AppException(AuthExceptionEnum.PropertyNotAccess, name, type.FullName);
            //type.FullName, String.Format("A property called {0} can't be accessed for type {1}.", name));

            return info.GetValue(this, null);
        }

        public void BeginTran()
        {
            context.Database.BeginTransaction();
        }

        public void CommitTran()
        {
            context.Database.CommitTransaction();
        }

        public void RollbackTran()
        {
            var transaction = context.Database.CurrentTransaction;
            if (transaction != null)
                context.Database.RollbackTransaction();
        }
    }
}

using MediatR;
using CREDIT.Auth.Core.Entities.Logging;
using CREDIT.Auth.Core.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Auth.Infrastructure.Service.Log
{
    public class AuthLogEventHandler : INotificationHandler<AuthLogEvent>
    {
        private readonly IUnitOfWorkLog _unitOfWork;

        public AuthLogEventHandler(IUnitOfWorkLog unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public Task Handle(AuthLogEvent notification, CancellationToken cancellationToken)
        {
            if (notification.Log is FileLog)
            {
                _unitOfWork.FileLog.AddAsync(notification.Log as FileLog, cancellationToken);
            }
            if (notification.Log is UserLog)
            {
                _unitOfWork.UserLog.AddAsync(notification.Log as UserLog, cancellationToken);
            }
            if (notification.Log is AuthenticateLog)
            {
                _unitOfWork.AuthenticateLog.AddAsync(notification.Log as AuthenticateLog, cancellationToken);
            }             
            if (notification.Log is NotificationLog)
            {
                _unitOfWork.NotificationLog.AddAsync(notification.Log as NotificationLog, cancellationToken);
            }
            if (notification.Log is TicketLog)
            {
                _unitOfWork.TicketLog.AddAsync(notification.Log as TicketLog, cancellationToken);
            }
            if (notification.Log is CaptchaLog)
            {
                _unitOfWork.CaptchaLog.AddAsync(notification.Log as CaptchaLog, cancellationToken);
            }
            _unitOfWork.CompleteAsync(cancellationToken);
            return Task.CompletedTask;
        }
    }
}

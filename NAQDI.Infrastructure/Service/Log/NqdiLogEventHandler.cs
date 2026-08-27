using MediatR;
using CREDIT.AutoLeasing.Core.Entities.Logs.Providers;
using CREDIT.Core.Entities.Logs.Aqar;
using CREDIT.Core.Entities.Logs.Logging;
using CREDIT.Core.Entities.Logs.Providers;
using CREDIT.Core.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Infrastructure.Service.Log
{
    public class NqdiLogEventHandler : INotificationHandler<NqdiLogEvent>
    {
        private readonly IUnitOfWorkLog _unitOfWork;

        public NqdiLogEventHandler(IUnitOfWorkLog unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(NqdiLogEvent notification, CancellationToken cancellationToken)
        {
            if (notification.Log is FileLog)
            {
                await _unitOfWork.FileLog.AddAsync(notification.Log as FileLog, cancellationToken);
            }
            else if (notification.Log is SmsLog)
            {
                await _unitOfWork.SmsLog.AddAsync(notification.Log as SmsLog, cancellationToken);
            }
            else if(notification.Log is InquiryLog)
            {
                await _unitOfWork.InquiryLog.AddAsync(notification.Log as InquiryLog, cancellationToken);
            }
            else if(notification.Log is LookupLog)
            {
                await _unitOfWork.LookupLog.AddAsync(notification.Log as LookupLog, cancellationToken);
            }
            else if (notification.Log is FundingRequestLog)
            {
                await _unitOfWork.FundingRequestLog.AddAsync(notification.Log as FundingRequestLog, cancellationToken);
            }
            else if(notification.Log is AlrajhiIntegration)
            {
                await _unitOfWork.AlrajhiIntegration.AddAsync(notification.Log as AlrajhiIntegration, cancellationToken);
            }
            else if (notification.Log is AlarabiIntegration)
            {
                await _unitOfWork.AlarabiIntegration.AddAsync(notification.Log as AlarabiIntegration, cancellationToken);
            }
            else if (notification.Log is AlahliIntegration)
            {
                await _unitOfWork.AlahliIntegration.AddAsync(notification.Log as AlahliIntegration, cancellationToken);
            }
            else if (notification.Log is FinalApprovalLog)
            {
                await _unitOfWork.FinalApprovalLog.AddAsync(notification.Log as FinalApprovalLog, cancellationToken);
            }
            else if (notification.Log is ProfileLog)
            {
                _unitOfWork.ProfileLog.AddAsync(notification.Log as ProfileLog, cancellationToken);
            }
            else if (notification.Log is PrividerNotificationLog)
            {
                ((PrividerNotificationLog)notification.Log).Id = 0;
                await _unitOfWork.PrividerNotificationLog.AddAsync(notification.Log as PrividerNotificationLog, cancellationToken);
            }
            else if (notification.Log is AccountCreationLog)
            {
                await _unitOfWork.AccountCreationLog.AddAsync(notification.Log as AccountCreationLog, cancellationToken);
            }
            else if (notification.Log is SbnIntegration)
            {
                await _unitOfWork.SbnIntegration.AddAsync(notification.Log as SbnIntegration, cancellationToken);
            }
            else if (notification.Log is SabIntegration)
            {
                await _unitOfWork.SabIntegration.AddAsync(notification.Log as SabIntegration, cancellationToken);
            }
            else if (notification.Log is AljaziraIntegration)
            {
                await _unitOfWork.AljaziraIntegration.AddAsync(notification.Log as AljaziraIntegration, cancellationToken);
            }
            else if (notification.Log is AlbiladIntegration)
            {
                await _unitOfWork.AlbiladIntegration.AddAsync(notification.Log as AlbiladIntegration, cancellationToken);
            }
            else if (notification.Log is AlinmaIntegration)
            {
                await _unitOfWork.AlinmaIntegration.AddAsync(notification.Log as AlinmaIntegration, cancellationToken);
            }
            else if (notification.Log is SayarahIntegration)
            {
                await _unitOfWork.SayarahIntegration.AddAsync(notification.Log as SayarahIntegration, cancellationToken);
            }
            else if (notification.Log is AqarIntegration)
            {
                await _unitOfWork.AqarIntegrationLog.AddAsync(notification.Log as AqarIntegration, cancellationToken);
            }
            else if (notification.Log is WatheqIntegration)
            {
                await _unitOfWork.WatheqIntegrationLoq.AddAsync(notification.Log as WatheqIntegration, cancellationToken);
            }
            await _unitOfWork.CompleteAsync(cancellationToken);
            
        }
    }
}

using MediatR;
using CREDIT.Integration.Core.UnitOfWork;

namespace CREDIT.Integration.Infrastructure.Service
{
    public class IntegrationLogEventHandler : INotificationHandler<IntegrationLogEvent>
    {
        private readonly IUnitOfWorkLog _unitOfWork;
        private readonly InMemoryMessageQueue _queue;
        public IntegrationLogEventHandler(IUnitOfWorkLog unitOfWork, InMemoryMessageQueue queue)
        {
            _unitOfWork = unitOfWork;
            _queue = queue;
        }

        public async Task Handle(IntegrationLogEvent notification, CancellationToken cancellationToken)
        {
            Serilog.Log.Information("send IntegrationLogEvent");
            await _queue.Writer.WriteAsync(notification.Log, cancellationToken);
        }
    }
}

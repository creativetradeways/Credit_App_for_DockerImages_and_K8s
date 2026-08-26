using MediatR;
using LogBase = CREDIT.Integration.Core.Entities.Logging.Log;

namespace CREDIT.Integration.Infrastructure.Service
{
    public class IntegrationLogEvent : INotification
    {
        public IntegrationLogEvent()
        {
            
        }
        public IntegrationLogEvent(LogBase log)
        {
            Log = log;
        }
        public LogBase Log { get; set; }
    }
}

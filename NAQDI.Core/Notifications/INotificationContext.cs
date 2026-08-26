using System.Threading;
using System.Threading.Tasks;
using CREDIT.Core.Dto. Notification.Output;

namespace CREDIT. Core.Notifications
{
    public interface INotificationContext
    {
        Task<bool> Send(GetNotificationOutput notificationDto, CancellationToken token);
    }
}

using System.Threading.Tasks;
using NAQDI.Core.Dto.Notification.Output;

namespace NAQDI.Core.Notifications
{
    public interface INotificationContext
    {
        Task<bool> Send(GetNotificationOutput notificationDto);
    }
}

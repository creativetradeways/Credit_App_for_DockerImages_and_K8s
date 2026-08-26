using System.Threading.Tasks;
using NAQDI.AutoLeasing.Core.Dto.AutoLeasing.Notification.Output;

namespace NAQDI.AutoLeasing.Core.Notifications
{
    public interface INotificationContext
    {
        Task<bool> Send(GetNotificationOutput notificationDto);
    }
}

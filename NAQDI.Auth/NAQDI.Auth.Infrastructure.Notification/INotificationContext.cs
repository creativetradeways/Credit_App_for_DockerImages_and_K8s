using System.Threading.Tasks;
using CREDIT.Auth.Core.Dto.IDto.Notification;

namespace CREDIT.Auth.Infrastructure.Notification
{
    public interface INotificationContext
    {
        Task<bool> Send(NotificationDto notificationDto, string channel);
    }
}

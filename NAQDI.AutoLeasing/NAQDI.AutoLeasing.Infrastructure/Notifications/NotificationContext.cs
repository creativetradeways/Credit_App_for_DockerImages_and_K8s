using System.Threading.Tasks;
using Microsoft.AspNetCore.SignalR;
using NAQDI.AutoLeasing.Core.Dto.AutoLeasing.Notification.Output;
using NAQDI.AutoLeasing.Core.Notifications;

namespace NAQDI.AutoLeasing.Infrastructure.Notifications
{

    public class NotificationContext : INotificationContext
    {
        private readonly IHubContext<NotificationHub> _context;
            
        public NotificationContext(IHubContext<NotificationHub> context)
        {
            this._context = context;
        }
       
        private async Task<bool> SendNotification(GetNotificationOutput notificationDto)
        {
            if (NotificationHub.ConnectedUsersIds.Contains(notificationDto.UserId))
            {  
                await _context.Clients.User(notificationDto.UserId).SendAsync("UserMessages", notificationDto);
                return  true;
            }
            return false;
        }

        public  async Task<bool> Send(GetNotificationOutput notificationDto)
        {
            return await SendNotification(notificationDto);
        }

      

    }
}

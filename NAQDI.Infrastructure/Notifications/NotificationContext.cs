using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.SignalR;
using CREDIT.Core.Dto.Notification.Output;
using CREDIT.Core.Notifications;

namespace CREDIT.Infrastructure.Notifications
{

    public class NotificationContext : INotificationContext
    {
        private readonly IHubContext<NotificationHub> _context;
            
        public NotificationContext(IHubContext<NotificationHub> context)
        {
            this._context = context;
        }
       
        private async Task<bool> SendNotification(GetNotificationOutput notificationDto, CancellationToken token)
        {
            if (NotificationHub.ConnectedUsersIds.Contains(notificationDto.UserId))
            {  
                await _context.Clients.User(notificationDto.UserId).SendAsync("UserMessages", notificationDto, token);
                return  true;
            }
            return false;
        }

        public  async Task<bool> Send(GetNotificationOutput notificationDto , CancellationToken token)
        {
            return await SendNotification(notificationDto,token);
        }

      

    }
}

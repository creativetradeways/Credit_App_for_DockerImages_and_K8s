using System.Threading.Tasks;
using Microsoft.AspNetCore.SignalR;
using CREDIT.Auth.Core.Dto.IDto.Notification;
using CREDIT.Auth.Core.Entities.Logging;
using Newtonsoft.Json;
using CREDIT.Auth.Infrastructure.Notification.Hubs;

namespace CREDIT.Auth.Infrastructure.Notification
{

    public class NotificationContext : INotificationContext
    {
        private readonly IHubContext<NotificationHub> context;

        public NotificationContext(IHubContext<NotificationHub> context)
        {
            this.context = context;
        }

        public async Task<bool> Send(NotificationDto notificationDto, string channel) // UserMessages, nafath
        {
            try
            {
                Serilog.Log.Information($"Notification send started");

                if (NotificationHub._connectedSessionIds != null && NotificationHub._connectedSessionIds.Count > 0 && NotificationHub._connectedSessionIds.ContainsKey(notificationDto.SessionId))
                {
                    var connectionId = NotificationHub._connectedSessionIds[notificationDto.SessionId];

                    Serilog.Log.Information($"Notification send to connectionId:{connectionId} data {notificationDto}");
                    await context.Clients.Client(connectionId).SendAsync("clientMethodName", JsonConvert.SerializeObject(notificationDto));
                    return true;
                }
            }
            catch (System.Exception ex)
            {
                Serilog.Log.Error(ex, "Notification send error");
            }
            return false;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.SignalR;

namespace NAQDI.PropertyLoan.Infrastructure.Notifications
{
  
    public class NotificationHub : Hub
    {
        public static List<string> ConnectedUsersIds = new List<string>();
        public override  Task OnConnectedAsync()
        {
            ConnectedUsersIds.Add(Context.UserIdentifier);
            return base.OnConnectedAsync();
        }
        
        public override Task OnDisconnectedAsync(Exception exception)
        {
            ConnectedUsersIds.Remove(Context.UserIdentifier);
            return base.OnDisconnectedAsync(exception);
        }
    }

}

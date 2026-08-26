using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Org.BouncyCastle.Asn1.Ocsp;

namespace CREDIT.Auth.Infrastructure.Notification.Hubs
{
    [Authorize]
    public class NotificationHub : Hub
    {
        public static ConcurrentDictionary<string, string> _connectedSessionIds = new();
        //public void GetDataFromClient(string sessionId, string connectionId)
        //{
        //    var connectionIds = _connectedSessionIds[sessionId];
        //    foreach (string item in connectionIds)
        //    {
        //        Clients.Client(item).SendAsync("clientMethodName", $"Updated sessionId {sessionId}");
        //    }
        //}
        public override Task OnConnectedAsync()
        {
            try
            {
                Serilog.Log.Information("Signalr OnConnectedAsync started");
                var connectionId = Context.ConnectionId;
                Serilog.Log.Information($"Signalr OnConnectedAsync connectionId {connectionId}");

                var sessionId = Context.User.Identities.FirstOrDefault().FindFirst("sessionId").Value;
                Serilog.Log.Information($"Signalr OnConnectedAsync sessionId {sessionId}");

                _connectedSessionIds[sessionId] = connectionId;

                Clients.Client(connectionId).SendAsync("WelcomeMethodName", connectionId);
                Serilog.Log.Information($"Signalr OnConnectedAsync sendAsync");

                return base.OnConnectedAsync();
            }
            catch(Exception ex)
            {
                Serilog.Log.Error(ex,"Signalr OnConnectedAsync");
                return null;
            }
        }
        public override Task OnDisconnectedAsync(Exception exception)
        {
            var connectionId = Context.ConnectionId;
            var sessionId = Context.User.Identities.FirstOrDefault().FindFirst("sessionId").Value;            
            _connectedSessionIds.TryRemove(sessionId, out _);
            return base.OnDisconnectedAsync(exception);
        }

        public static string GetConnectionId(string sessionId)
        {
            return _connectedSessionIds.TryGetValue(sessionId, out var connId) ? connId : null;
        }

    }

}

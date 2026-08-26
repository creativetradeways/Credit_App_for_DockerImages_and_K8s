using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using CREDIT.Auth.Core.Dto.IDto.Notification;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Nest;
using Newtonsoft.Json;
using Org.BouncyCastle.Asn1.Ocsp;

namespace CREDIT.Auth.Infrastructure.Notification.Hubs
{
    //[Authorize]
    public class RegistrationHub : Hub
    {
        public static string _connectionId;

        public override Task OnConnectedAsync()
        {
            try
            {
                Serilog.Log.Information("Signalr RegistrationHub OnConnectedAsync started");
                _connectionId = Context.ConnectionId;
                Serilog.Log.Information($"Signalr RegistrationHub OnConnectedAsync connectionId {_connectionId}");                

                Clients.Client(_connectionId).SendAsync("WelcomeMethodName", _connectionId);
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
            _connectionId = null;                      
            return base.OnDisconnectedAsync(exception);
        }
    }
}

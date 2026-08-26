using Microsoft.AspNetCore.SignalR;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CREDIT.Integration.Api.Hubs
{
    public interface ISignalrDemoHub
    {
        Task DisplayMessage(string message);
    }
    public class SignalrDemoHub : Hub<ISignalrDemoHub>
    {
        public void Hello()
        {
            Clients.Caller.DisplayMessage("Hello from the SignalrDemoHub!");
        } 

    }
}

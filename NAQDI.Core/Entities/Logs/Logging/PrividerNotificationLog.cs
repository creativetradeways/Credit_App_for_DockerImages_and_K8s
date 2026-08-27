using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT. Core.Entities.Logs.Logging
{
    public class PrividerNotificationLog: Log
    {
        public static PrividerNotificationLog Create(string Method, string ServerIp, string Channel, string UserAgent, string UserIp, string Input)
        {
            PrividerNotificationLog obj = new PrividerNotificationLog();
            obj.CreateDate = DateTime.Now;
            obj.Method = Method;
            obj.ServerIp = ServerIp;
            obj.Channel = Channel;
            obj.UserAgent = UserAgent;
            obj.UserIp = UserIp;
            obj.Input = Input;

            return obj;
        }
        private PrividerNotificationLog() { }
        
    }
}

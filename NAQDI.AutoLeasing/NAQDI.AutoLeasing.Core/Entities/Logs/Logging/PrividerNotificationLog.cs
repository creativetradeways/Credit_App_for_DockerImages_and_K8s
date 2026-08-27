using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NAQDI.AutoLeasing.Core.Entities.Logs.Logging
{
    public class PrividerNotificationLog : Log
    {
        public PrividerNotificationLog() { }
        public PrividerNotificationLog(string method
           , string queryString
           , string input
           , DateTime createDate
           , string createUser
           , string serverIp
           , string channel
           , string userIp
           , string serviceResponseTimeInSeconds
           , string errorCode
           , string errorDescription
           , string innerException
           , string userAgent
           ) : base(method
               , queryString
               , input
               , createDate
               , createUser
               , serverIp
               , channel
               , userIp
               , serviceResponseTimeInSeconds
               , errorCode
               , errorDescription
               , innerException
               , userAgent)
        {

        }
    }
}

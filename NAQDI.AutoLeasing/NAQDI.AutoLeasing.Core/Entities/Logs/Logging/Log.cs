using System;
using NAQDI.AutoLeasing.Core.Entities.Base;

namespace NAQDI.AutoLeasing.Core.Entities.Logs.Logging
{
    public class Log : Entity
    {
        public Log()
        {
        }

        public Log(string method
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
            )
        {
            this.Method = method;
            this.QueryString = queryString;
            this.Input = input;
            this.CreateDate = createDate;
            this.CreateUser = createUser;
            this.ServerIp = serverIp;
            this.Channel = channel;
            this.UserIp = userIp;
            this.ServiceResponseTimeInSeconds = serviceResponseTimeInSeconds;
            this.ErrorCode = errorCode;
            this.ErrorDescription = errorDescription;
            this.InnerException = innerException;
            UserAgent = userAgent;
        }
        public string Method { get; set; }
        public string QueryString { get; set; }
        public string Input { get; set; }
        public DateTime CreateDate { get; set; }
        public string CreateUser { get; set; }
        public string ServerIp { get; set; }
        public string Channel { get; set; }
        public string UserIp { get; set; }
        public string ServiceResponseTimeInSeconds { get; set; }
        public string ErrorCode { get; set; }
        public string ErrorDescription { get; set; }
        public string InnerException { get; set; }
        public string UserAgent { get; set; }
    }
}

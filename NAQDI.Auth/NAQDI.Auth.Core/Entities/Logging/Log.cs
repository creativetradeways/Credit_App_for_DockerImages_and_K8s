using System;
using CREDIT.Auth.Core.Entities.Base;

namespace CREDIT.Auth.Core.Entities.Logging
{
    public class Log:Entity , ILog
    {
        public Log()
        {
        }

        public Log(string Method
            , string QueryString
            , string Input
            , DateTime CreateDate
            , string CreateUser
            , string ServerIP
            , string Channel
            , string UserIP
            , string ServiceResponseTimeInSeconds
            , string ErrorCode
            , string ErrorDescription
            , string InnerException
            , string userAgent
            )
        {
            this.Method = Method;
            this.QueryString = QueryString;
            this.Input = Input;
            this.CreateDate = CreateDate;
            this.CreateUser = CreateUser;
            this.ServerIP = ServerIP;
            this.Channel = Channel;
            this.UserIP = UserIP;
            this.ServiceResponseTimeInSeconds = ServiceResponseTimeInSeconds;
            this.ErrorCode = ErrorCode;
            this.ErrorDescription = ErrorDescription;
            this.InnerException = InnerException;
            this.UserAgent = userAgent;
        }
        public string Method { get; set; }
        public string QueryString { get; set; }
        public string Input { get; set; }
        public DateTime CreateDate { get; set; }
        public string CreateUser { get; set; }
        public string ServerIP { get; set; }
        public string Channel { get; set; }
        public string UserIP { get; set; }
        public string ServiceResponseTimeInSeconds { get; set; }
        public string ErrorCode { get; set; }
        public string ErrorDescription { get; set; }
        public string InnerException { get; set; }
        public string UserAgent { get; set; }
    }
}

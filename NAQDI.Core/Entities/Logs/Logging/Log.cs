using System;
using CREDIT. Core.Entities.Base;

namespace CREDIT. Core.Entities.Logs.Logging
{
    public class Log : Entity , ILog
    {
        protected Log()
        {
        }

        protected Log(string method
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
            , int productTypeId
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
            this.UserAgent = userAgent;
            this.ProductTypeId = productTypeId;
        }

        public void SetError(string code, string description)
        {
            this.ErrorCode = code;
            this.ErrorDescription = description;
        }

        public string Method { get; protected set; }
        public string QueryString { get; protected set; }
        public string Input { get; protected set; }
        public DateTime CreateDate { get; protected set; }
        public string CreateUser { get; protected set; }
        public string ServerIp { get; protected set; }
        public string Channel { get; protected set; }
        public string UserIp { get; protected set; }
        public string ServiceResponseTimeInSeconds { get; protected set; }
        public string ErrorCode { get; protected set; }
        public string ErrorDescription { get; protected set; }
        public string InnerException { get; set; }
        public string UserAgent { get; protected set; }
        public int ProductTypeId { get; protected set; }

    }
}

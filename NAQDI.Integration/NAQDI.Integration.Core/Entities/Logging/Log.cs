using System;
using CREDIT.Integration.Core.Entities.Base;
using Nest;

namespace CREDIT.Integration.Core.Entities.Logging
{
    [ElasticsearchType(IdProperty = nameof(Id))]
    public class Log : ILog
    {
        [Text(Name = "Id")]
        public string Id { get; set; } = Guid.NewGuid().ToString();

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
        [Text(Name = "method")]
        public string? Method { get; set; }
        
        [Text(Name = "query-string")]
        public string? QueryString { get; set; }

        [Text(Name = "input")]
        public string? Input { get; set; }
        
        [Date(Name = "create-date")]
        public DateTime CreateDate { get; set; }

        [Text(Name = "create-user")]
        public string? CreateUser { get; set; }

        [Text(Name = "server-ip")]
        public string? ServerIP { get; set; }

        
        [Text(Name = "channel")]
        public string? Channel { get; set; }

        [Text(Name = "user-ip")]
        public string? UserIP { get; set; }

        [Text(Name = "service-response-time-in-seconds")]
        public string? ServiceResponseTimeInSeconds { get; set; }
        
        [Text(Name = "error-code")]
        public string? ErrorCode { get; set; }
        
        [Text(Name = "error-description")]
        public string? ErrorDescription { get; set; }
        
        [Text(Name = "inner-exception")]
        public string? InnerException { get; set; }
        
        [Text(Name = "user-agent")]
        public string? UserAgent { get; set; }
        
        [Text(Name = "request")]
        public string? Request { set; get; }
        
        [Text(Name = "response")]
        public string? Response { set; get; }
        
        [Text(Name = "client-id")]
        public string? ClientId { get; set; }

    }
}

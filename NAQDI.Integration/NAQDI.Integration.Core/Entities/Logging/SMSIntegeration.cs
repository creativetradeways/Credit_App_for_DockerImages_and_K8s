using System;
using Nest;
namespace CREDIT.Integration.Core.Entities.Logging
{
    public class SMSIntegeration : Log
    {
        [Text(Name = "request")]
        public string Request { set; get; }
        
        [Text(Name = "response")]
        public string Response { set; get; }
        
        [Text(Name = "client-id")]
        public string ClientId { get; set; }
        
        [Text(Name = "mobile-number")]
        public string MobileNumber { get; set; }
        
        [Text(Name = "sms-message")]
        public string SMSMessage { get; set; }
        
        [Text(Name = "sms-provider")]
        public string SMSProvider { get; set; }
        
        [Text(Name = "service-url")]
        public string ServiceURL { get; set; }
        
        [Text(Name = "module")]
        public string Module { get; set; }

        public SMSIntegeration() : base()
        {

        }
        public SMSIntegeration(string Method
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
            ) : base(Method
                , QueryString
                , Input
                , CreateDate
                , CreateUser
                , ServerIP
                , Channel
                , UserIP
                , ServiceResponseTimeInSeconds
                , ErrorCode
                , ErrorDescription
                , InnerException
                , userAgent)
        {

        }
    }
}

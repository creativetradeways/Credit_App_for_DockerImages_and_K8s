using CREDIT.Integration.Core.Entities.Integeration.Yakeen;
using System;
using System.ComponentModel.DataAnnotations.Schema;
using Nest;

namespace CREDIT.Integration.Core.Entities.Logging
{
    [Table(nameof(BlackListIntegration), Schema = "Intg")]
    public class BlackListIntegration : Log
    {

        [Text(Name = "request-id")]
        public string RequestId { set; get; }
        
        [Text(Name = "provider-id")]
        public int? ProviderId { set; get; }
        
        [Text(Name = "provider-name")]
        public string ProviderName { set; get; }


        public BlackListIntegration() : base()
        {

        }
        public BlackListIntegration(string Method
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

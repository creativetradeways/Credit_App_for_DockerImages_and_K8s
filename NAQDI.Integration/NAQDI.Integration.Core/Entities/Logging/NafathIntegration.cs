using System;
using System.ComponentModel.DataAnnotations.Schema;
using Nest;

namespace CREDIT.Integration.Core.Entities.Logging
{
    [Table(nameof(NafathIntegration), Schema = "Intg")]
    public class NafathIntegration : Log
    {
        [Text(Name = "request-id")]
        public string RequestId { set; get; }

        public NafathIntegration() : base()
        {

        }
        public NafathIntegration(string Method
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

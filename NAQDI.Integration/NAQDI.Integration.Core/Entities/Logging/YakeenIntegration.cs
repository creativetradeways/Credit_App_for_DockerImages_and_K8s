using System;
using System.ComponentModel.DataAnnotations.Schema;
using Nest;

namespace CREDIT.Integration.Core.Entities.Logging
{
    [Table(nameof(YakeenIntegration), Schema = "Intg")]
    public class YakeenIntegration : Log
    {

        [Text(Name = "date-of-birth")]
        public string DateOfBirth { get; set; }

        public YakeenIntegration() : base()
        {

        }
        public YakeenIntegration(string Method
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

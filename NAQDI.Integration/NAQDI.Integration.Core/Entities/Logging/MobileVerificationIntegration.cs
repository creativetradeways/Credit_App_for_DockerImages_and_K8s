using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nest;

namespace CREDIT.Integration.Core.Entities.Logging
{
    [Table(nameof(MobileVerificationIntegration), Schema = "Intg")]
    public class MobileVerificationIntegration : Log
    {
        [Text(Name = "phone-number")]
        public string PhoneNumber { get; set; }
        public MobileVerificationIntegration() : base()
        {

        }
        public MobileVerificationIntegration(string Method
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
            //
        }
    }
}

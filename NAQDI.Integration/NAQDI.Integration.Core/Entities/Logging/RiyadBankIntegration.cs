using System.ComponentModel.DataAnnotations.Schema;
using Nest;

namespace CREDIT.Integration.Core.Entities.Logging
{
    [Table(nameof(RiyadBankIntegration), Schema = "Intg")]
    public class RiyadBankIntegration : Log
    {
        public RiyadBankIntegration() : base()
        {

        }
        public RiyadBankIntegration(string Method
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

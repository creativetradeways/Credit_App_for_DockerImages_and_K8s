using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Auth.Core.Entities.Logging
{
    public  class CaptchaLog : Log
    {
        public string Request { set; get; }
        public string Response { set; get; }
        public string ClientId { get; set; }

        public CaptchaLog() : base()
        {

        }
        public CaptchaLog(string Method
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

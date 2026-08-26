using System;

namespace CREDIT.Auth.Core.Entities.Logging
{
    public class FileLog : Log
    {
        public FileLog() : base()
        {

        }
        public FileLog(string Method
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
            ,string userAgent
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
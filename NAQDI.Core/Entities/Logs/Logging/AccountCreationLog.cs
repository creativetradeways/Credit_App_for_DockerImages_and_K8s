using System;

namespace CREDIT. Core.Entities.Logs.Logging
{
    public class AccountCreationLog : Log
    {
        private AccountCreationLog() : base()
        {

        }
        public AccountCreationLog(string method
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
            ) : base(method
                , queryString
                , input
                , createDate
                , createUser
                , serverIp
                , channel
                , userIp
                , serviceResponseTimeInSeconds
                , errorCode
                , errorDescription
                , innerException
                , userAgent
                , productTypeId)
        {
            //
        }
    }
}
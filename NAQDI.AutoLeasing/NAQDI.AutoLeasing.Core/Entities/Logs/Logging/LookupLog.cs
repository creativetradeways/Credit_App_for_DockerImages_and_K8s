using System;

namespace NAQDI.AutoLeasing.Core.Entities.Logs.Logging
{
    public class LookupLog : Log
    {
        public LookupLog() : base()
        {

        }
        public LookupLog(string method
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
                , userAgent)
        {

        }

    }
}

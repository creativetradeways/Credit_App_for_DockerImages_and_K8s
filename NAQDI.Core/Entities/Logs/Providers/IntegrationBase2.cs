using System;
using CREDIT.Core.Entities.Base;
using CREDIT.Core.Entities.Logs.Logging;

namespace CREDIT.Core.Entities.Logs.Providers
{
    public class IntegrationBase : Entity , ILog 
    {
        public string Method { get; set ; }

        public string QueryString { get; set; }
        public string Input { get; set; }
        public DateTime CreateDate { get; set; }
        public string CreateUser { get; set; }
        public string ServerIp { get; set; }
        public string Channel { get; set; }
        public string UserIp { get; set; }
        public string ServiceResponseTimeInSeconds { get; set; }
        public string ErrorCode { get; set; }
        public string ErrorDescription { get; set; }
        public string InnerException { get; set; }
        public string UserAgent { get; set; }
        public string Request { get; set; }
        public string Response { get; set; }
        public long? ProviderId { get; set; }
        public string ProviderName { get; set; }
        public string ReferenceId { get; set; }
        public string ExternalId { get; set; }
        public string ServiceUrl { get; set; }

    }
}

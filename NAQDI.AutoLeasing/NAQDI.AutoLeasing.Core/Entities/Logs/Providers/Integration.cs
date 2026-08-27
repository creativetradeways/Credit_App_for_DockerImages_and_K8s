using System;
using NAQDI.AutoLeasing.Core.Entities.Base;

namespace NAQDI.AutoLeasing.Core.Entities.Logs.Providers
{
    public class Integration : Entity
    {
        public string Method { get; set; }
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

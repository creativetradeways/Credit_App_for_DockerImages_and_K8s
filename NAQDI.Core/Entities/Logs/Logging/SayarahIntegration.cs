using CREDIT.Core.Entities.Logs.Providers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Core.Entities.Logs.Logging

{
    [Table(nameof(SayarahIntegration))]
    public class SayarahIntegration  :ILog
    {
        public long Id { get; set; }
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
        public string ExternalId { get; set; }
        public string ServiceUrl { get; set; }
        public string ReferenceId { get; set; }
    }
}

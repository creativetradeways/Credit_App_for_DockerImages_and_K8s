using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CREDIT.Core.Entities.Logs.Logging
{
	[Table(nameof(Yakeenlog))]
	public class Yakeenlog : ILog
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
		public string Nin { get; set; }
		[StringLength(255)]
		public string ServiceURL { get; set; }
	}
}

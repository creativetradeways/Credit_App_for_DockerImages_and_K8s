
using System;

namespace NQDI.Admin.Application.Dto
{
	public class ServiceProviderLogDto : EntityDto
	{
		public string Request { get; set; }
		public string Response { get; set; }
		public string ClientId { get; set; }
		public string UserAgent { get; set; }
		
		public string Method { get; set; }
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
		public string serviceType { get; set; }
		public int serviceNum { get; set; }
	}
}

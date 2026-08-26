using Nest;
using System.ComponentModel.DataAnnotations.Schema;

namespace CREDIT.Integration.Core.Entities.Logging
{
	[Table(nameof(LeanIntegration), Schema = "Intg")]
	public class LeanIntegration : Log
	{

		[Text(Name = "results_id")]
		public string ResultsId { get; set; }
		public string Iban { get; set; }

		public LeanIntegration() : base()
		{

		}
		public LeanIntegration(string Method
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

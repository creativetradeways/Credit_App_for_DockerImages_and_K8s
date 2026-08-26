using System;
namespace NQDI.Admin.Application.Dto
{
	public class FinanceProviderLogDto : EntityDto
	{
		public string Request { get; set; }
		public string Response { get; set; }
		public string ReferenceId { get; set; }
		public string Method { get; set; }
		public DateTime CreateDate { get; set; }
		public string ErrorCode { get; set; }
		public string ErrorDescription { get; set; }
		public string ProviderName { get; set; }
		public int ProviderId { get; set; }
	}
}

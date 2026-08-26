using System;
namespace NQDI.Admin.Application.Dto
{
	public class FinanceDto : EntityDto
	{
		public string CreateUser { get; set; }
		public string CreateUserName { get; set; }
		public DateTime CreateDate { get; set; }
		public string ExternalId { get; set; }
		public string ReferenceId { get; set; }
		public string QuotationNo { get; set; }
		public string UserId { get; set; }
		public string UserName { get; set; }
		public string Key { get; set; }
		public long ProviderId { get; set; }
		public string ProviderName { get; set; }
		public int ProductTypeId { get; set; }
		public int ProcessingTries { get; set; }
		public string ServiceRequest { get; set; }
		public string ServiceResponse { get; set; }
		public string ErrorCode { get; set; }
		public string ErrorDescription { get; set; }
		public DateTime? ProccessedOn { get; set; }
		public virtual NaqdiUserDto User { get; set; }
	}
}

using System;

namespace NQDI.Admin.Application.Dto
{
	public class ApprovementQueueDto : EntityDto
	{
		public string CreateUser { get; set; }
		public string CreateUserName { get; set; }
		public string UpdateUser { get; set; }
		public string UpdateUserName { get; set; }
		public DateTime CreateDate { get; set; }
		public DateTime? UpdateDate { get; set; }
		public bool IsDeleted { get; set; }
		public string DeleteUserId { get; set; }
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
		public double ServiceResponseTimeInSeconds { get; set; }
		public string Channel { get; set; }
		public string ServerIp { get; set; }
		public int ErrorCode { get; set; }
		public string ErrorDescription { get; set; }
		public DateTime? ProccessedOn { get; set; }
		public bool IsLocked { get; set; }
		public bool IsCancelled { get; set; }
		public DateTime CancelationDate { get; set; }
		public string CancelledBy { get; set; }
		public virtual NaqdiUserDto User { get; set; }
	}
}

using System;
namespace NQDI.Admin.Application.Dto
{
	public class ProviderDto : EntityDto
	{
		public string NameAr { get; set; }
		public string NameEn { get; set; }
		public string Key { get; set; }
		public string BankCode { get; set; }
		public string DescriptionAr { get; set; }
		public string DescriptionEn { get; set; }
		public int MaxTrials { get; set; }
		public string QuotaionUrl { get; set; }
		public string ApprovalUrl { get; set; }
		public string InitialQuotaionUrl { get; set; }
		public DateTime? LastEnd { get; set; }
		public DateTime? LastStart { get; set; }
		public DateTime? LastSuccess { get; set; }
		public bool IsDeleted { get; set; }
		public string IsActive { get; set; }
		public string Email { get; set; }
		public string PhoneNumber { get; set; }
        public int? ProviderTypeId { get; set; }
    }
}

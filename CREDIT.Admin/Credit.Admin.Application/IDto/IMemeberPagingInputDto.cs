namespace NQDI.Admin.Core.IDto
{
    public interface IMemeberPagingInputDto : IPagingInputDto
	{
		public string email { get; set; }
		public string memberId { get; set; }
		public string sexCode { get; set; }
		public string maritalStatusCode { get; set; }
		public string isActiveFundingCode { get; set; }
	}
}

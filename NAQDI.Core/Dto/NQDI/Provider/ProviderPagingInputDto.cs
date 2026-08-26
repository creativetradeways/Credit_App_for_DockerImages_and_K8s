using System;

namespace CREDIT.Core.Dto.NQDI.Provider
{
	public class ProviderPagingInputDto : PagingInput//, IProviderPagingInputDto
	{
		public DateTime? FromDate { get; set; }
		public DateTime? ToDate { get; set; }
		public string ProviderName { get; set; }
		public string Email { get; set; }
		public string PhoneNumber { get; set; }
		public string isActive { get; set; }
	}
}

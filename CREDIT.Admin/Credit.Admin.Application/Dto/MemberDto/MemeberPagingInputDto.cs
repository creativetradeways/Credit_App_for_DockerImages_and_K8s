
using NQDI.Admin.Core.IDto;

namespace NQDI.Admin.Application.Dto.Notification
{
	public class MemeberPagingInputDto : PagingInputDto, IMemeberPagingInputDto
	{
		public string email { get; set; }
		public string memberId { get; set; }
		public string sexCode { get; set; }
		public string maritalStatusCode { get; set; }
		public string isActiveFundingCode { get; set; }
	}
}

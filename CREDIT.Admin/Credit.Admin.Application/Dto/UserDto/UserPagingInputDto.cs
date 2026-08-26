using NQDI.Admin.Core.IDto;

namespace NQDI.Admin.Application.Dto.UserDto
{
	public class UserPagingInputDto : PagingInputDto, IUserPagingInputDto
	{
		public long? DepartmentId { get; set; }
		public string PhoneNumber { get; set; }
		public string Email { get; set; }
		public string UserName { get; set; }
	}
}

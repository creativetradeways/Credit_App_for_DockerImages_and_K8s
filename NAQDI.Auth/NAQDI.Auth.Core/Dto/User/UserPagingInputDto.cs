using CREDIT.Auth.Core.Dto.IDto;

namespace CREDIT.Auth.Core.Dto.User
{
    public class UserPagingInputDto : PagingInputDto, IUserPagingInputDto
    {
        public long? DepartmentId { get; set; }

    }
}

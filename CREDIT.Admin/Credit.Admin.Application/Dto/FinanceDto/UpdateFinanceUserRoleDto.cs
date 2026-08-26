using CREDIT.Auth.Core.Enum;

namespace Credit.Admin.Application.Dto.FinanceDto
{
    public class UpdateFinanceUserRoleDto
    {
     
        public string UserId { get; set; }
        public FinanceUserRoleEnum Role { get; set; }
    }
}

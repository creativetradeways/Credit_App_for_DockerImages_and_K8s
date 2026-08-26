using CREDIT.Auth.Core.Enum;

namespace CREDIT.Auth.Core.Dto.User
{
    public class FinanceUserDto
    {
        public string? Id { get; set; }
        public string UserName { get; set; }
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public FinanceUserRoleEnum FinanceUserRole { get; set; }
    }
}

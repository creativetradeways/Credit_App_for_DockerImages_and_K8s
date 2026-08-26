using CREDIT.Auth.Core.Entities.Identity;
using CREDIT.Auth.Core.Enum;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CREDIT.Auth.Core.Entities.User
{
    [Table("FinanceUser")]
    public class FinanceUser
    {
        [Key]
        public int Id { set; get; }

        [ForeignKey(nameof(UserId))]
        public virtual ApplicationUser<string> User { get; private set; }
        public string UserId { set; get; }
        public FinanceUserRoleEnum FinanceUserRole { set; get; }
    }
}

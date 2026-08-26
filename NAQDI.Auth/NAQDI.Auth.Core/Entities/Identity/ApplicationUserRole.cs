using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations.Schema;

namespace CREDIT.Auth.Core.Entities.Identity
{

    [Table("UserRoles")]
    public class ApplicationUserRole <T> : IdentityUserRole<string>
    {
    }
}

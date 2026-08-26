using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;
using CREDIT.Auth.Core.Entities.Base;
using CREDIT.Auth.Core.Entities.Identity;

namespace CREDIT.Auth.Infrastructure.Identity
{
    [Table("Roles")]
    public class ApplicationRole<T> : IdentityRole, IFullAuditEntity<string>
    {
        public ApplicationRole() : base()
        {

        }

        public string? CreateUser { get; set; }
        public string CreateUserName { get; set; }
        public string? UpdateUser { get; set; }
        public string UpdateUserName { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime? UpdateDate { get; set; }
        public bool IsDeleted { get; set; }
        public string DeleteUserId { get; set; }
        public bool? IsAdmin { get; set; }
        public ICollection<ApplicationUser<string>> Users { get; set; }

    }
}

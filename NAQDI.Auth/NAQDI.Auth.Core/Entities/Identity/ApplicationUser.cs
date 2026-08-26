using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using CREDIT.Auth.Core.Entities.Departments;
using Microsoft.AspNetCore.Identity;

namespace CREDIT.Auth.Core.Entities.Identity
{
    [Table("Users")]
    public class ApplicationUser<T> : IdentityUser  
    {
        public ApplicationUser() : base()
        {}

        [MaxLength(256)]
        public override string UserName { get; set; }

        
        [MaxLength(50)]
        public string? ClientId { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime? UpdateDate { get; set; }

        [MaxLength(50)]
        public string ClientDateOfBirth { get; set; } 

        public DateTime? LastSuccessLogin { set; get; }

        public DateTime? PartialyDeleteDate { set; get; }
        public bool PartialyDeleted { get; set; }
        public DateTime? DeleteDate { set; get; }
        public bool IsDeleted { set; get; }
        public string LastLoggedInCountry { get; set; }
        public bool IsBlocked { set; get; }
        public DateTime BlockDate { get; set; }

        public int UserTypeId { get; set; }
        public virtual UserType UserType { get; set; }
        public int? ProviderId { get; set; }
        public string? ProductId { get; set; }
        public string Name { get; set; }

        public bool? ProviderUserIsActivated { get; set; }
        public DateTime? ProviderUserActivationTime { get; set; }
        public bool? AdminUserIsActivated { get; set; }
        public DateTime? AdminUserActivationTime { get; set; }
        public int? DepartmentId { get; set; }
        public Departments.Department Department { get; set; }

        // Add these properties
        public string PinHash { get; set; }

        public bool PinEnabled { get; set; }

        public int PinFailedAttempts { get; set; }

        public DateTime? PinLockoutEnd { get; set; }

    }
}

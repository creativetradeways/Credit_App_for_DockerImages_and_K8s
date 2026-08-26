using CREDIT.Auth.Core.Entities;
using CREDIT.Auth.Core.Entities.Base;
using CREDIT.Auth.Core.Entities.Complains;
using CREDIT.Auth.Core.Entities.Departments;
using CREDIT.Auth.Core.Entities.Identity;
using CREDIT.Auth.Core.Entities.Integeration;
using CREDIT.Auth.Core.Entities.Integeration.Notification;
using CREDIT.Auth.Core.Entities.Integeration.SMS;
using CREDIT.Auth.Core.Entities.Profile;
using CREDIT.Auth.Core.Entities.Tickets;
using CREDIT.Auth.Core.Entities.User;
using CREDIT.Auth.Core.Global;
using CREDIT.Auth.Infrastructure.Data.Extensions;
using CREDIT.Auth.Infrastructure.Identity;
using CREDIT.Core.Entities.Approval;
using CREDIT.Integration.Core.Entities.Integeration.Notification;
using CREDIT.Integration.Core.Entities.Integeration.Yakeen;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Auth.Infrastructure.Data
{
    public class NAQDIAuthContext : IdentityDbContext<ApplicationUser<string>, ApplicationRole<string>, string>
    {
        private readonly GlobalInfo globalInfo;     

        public NAQDIAuthContext(DbContextOptions<NAQDIAuthContext> options , GlobalInfo globalInfo ) : base(options)
        {
            this.globalInfo = globalInfo;       
        }

        public DbSet<CREDIT.Auth.Core.Entities.Integeration.Notification.Notification> Notifications { get; set; }
        public DbSet<UserOTP> UserOTP { get; set; }
        public DbSet<UserSession> UserSession { get; set; }
        public DbSet<SMSProviderSettings> SMSProviderSettings { get; set; }
        public DbSet<UserOTP> UserOTPs { get; set; }
        public DbSet<UserPassword> UserPasswords { get; set; } 
        public DbSet<Complain> Complain { get; set; }
        public DbSet<UserTicket> UserTickets { get; set; }
        public DbSet<ApplicationUser<string>> Users { get; set; }
        public DbSet<ApplicationRole<string>> Roles { get; set; }
        public DbSet<TicketType> TicketTypes { get; set; }
        public DbSet<UserTicketSource> UserTicketSource { get; set; } 
        public DbSet<UserTicketStatus> UserTicketStatus { get; set; } 
        public DbSet<UserTicketPriority> UserTicketPriority { get; set; } 
        public DbSet<Department> Departments { get; set; } 
        public DbSet<Device> Device { get; set; }
        public DbSet<UserTicketComment> UserTicketComment { get; set; }
        public DbSet<ComplainComment> ComplainComment { get; set; }
        public DbSet<FinanceUser> FinanceUser { get; set; }
        
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            SetGlobalFilters(builder);
            ApplyModelMapping(builder);
            ApplyConfigurations(builder);
            builder.AddSeedData();
        }
        private void ApplyModelMapping(ModelBuilder builder)
        {
        }

        #region SaveChanges 
        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            BeforeSaveProccess();

            return base.SaveChangesAsync(cancellationToken);
        }

        public override int SaveChanges()
        {
            BeforeSaveProccess();

            return base.SaveChanges();
        }

        public override int SaveChanges(bool acceptAllChangesOnSuccess)
        {
            BeforeSaveProccess();

            return base.SaveChanges(acceptAllChangesOnSuccess);
        }

        #endregion
        private void ApplyConfigurations(ModelBuilder builder)
        {
            builder.Entity<ApplicationUser<string>>().HasIndex(u => u.ClientId).IsUnique();
            builder.Entity<ApplicationUser<string>>().HasIndex(u => u.Email).IsUnique();
            builder.Entity<ApplicationUser<string>>().Property(u => u.ProductId).HasDefaultValue("1,2,3,4");
        }

        private void SetGlobalFilters(ModelBuilder builder)
        {
            builder.SetQueryFilterOnAllEntities<ISoftDelete>(p => !p.IsDeleted);
        }

        private void BeforeSaveProccess()
        {
            var changes = from e in ChangeTracker.Entries()
                          where e.State != EntityState.Unchanged
                          select e;

            foreach (var change in changes)
            {
                if (change.State == EntityState.Added)
                {
                    if (change.Entity is IAudit)
                    {
                        if(!string.IsNullOrEmpty(globalInfo.UserId))
                            ((IAudit)change.Entity).CreateUser = globalInfo.UserId;
                        if (!string.IsNullOrEmpty(globalInfo.UserName))
                            ((IAudit)change.Entity).CreateUserName = globalInfo.UserName;

                        ((IAudit)change.Entity).CreateDate = DateTime.Now;
                    }

                }
                else if (change.State == EntityState.Modified)
                {

                    if (change.Entity is IAudit
                        && ((change.Entity is IFullAudit && !((IFullAudit)change.Entity).IsDeleted) || change.Entity is not IFullAudit))
                    {
                        if (!string.IsNullOrEmpty(globalInfo.UserId))
                            ((IAudit)change.Entity).UpdateUser = globalInfo.UserId;
                        if (!string.IsNullOrEmpty(globalInfo.UserName))
                            ((IAudit)change.Entity).UpdateUserName = globalInfo.UserName;

                        ((IAudit)change.Entity).UpdateDate = DateTime.Now;
                    }

                    if (change.Entity is IFullAudit && ((IFullAudit)change.Entity).IsDeleted)
                    {
                        if (!string.IsNullOrEmpty(globalInfo.UserId))
                            ((IFullAudit)change.Entity).DeleteUserId = globalInfo.UserId;
                    }

                }
                else if (change.State == EntityState.Deleted)
                {

                }
            }
        }
    }
}

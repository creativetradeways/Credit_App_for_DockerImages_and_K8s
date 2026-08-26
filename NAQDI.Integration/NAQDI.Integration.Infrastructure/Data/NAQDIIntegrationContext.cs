using Microsoft.EntityFrameworkCore;
using CREDIT.Integration.Core.Entities.Base;
using CREDIT.Integration.Core.Global;
using CREDIT.Integration.Infrastructure.Data.Extensions;
using CREDIT.Integration.Core.Entities.Integeration.Dakhlee;
using CREDIT.Integration.Core.Entities.Integeration.Yakeen;
using CREDIT.Integration.Core.Entities.Integeration.Elm;
using CREDIT.Integration.Core.Entities.Integeration.Nafath;
using CREDIT.Integration.Core.Entities.Integeration.Simah;
using CREDIT.Integration.Core.Entities.Integeration.BlackList;
using CREDIT.Integration.Core.Entities.Integeration.Notification;
using CREDIT.Integration.Core.Entities.Integeration.Lean;
using CREDIT.Integration.Core.Entities.Integeration.HyperPay;

namespace CREDIT.Integration.Infrastructure.Data
{
    public class NAQDIIntegrationContext : DbContext
    {
        private readonly GlobalInfo globalInfo;     

        public NAQDIIntegrationContext(DbContextOptions<NAQDIIntegrationContext> options , GlobalInfo globalInfo ) : base(options)
        {
            this.globalInfo = globalInfo;       
        }

        public DbSet<YakeenAddress> YakeenAddresses { get; set; }
        public DbSet<YakeenClient> YakeenClients { get; set; }
        public DbSet<DakhleeClient> DakhleeClients { get; set; }
        public DbSet<YakeenToken> YakeenTokens { get; set; }
        public DbSet<SimahToken> SimahTokens { get; set; }
        public DbSet<MobileVerificationClient> ElmClients { get; set; }
        public DbSet<SimahClient> SimahClients { get; set; }
        public DbSet<BlackListServiceRequest> BlackListServiceRequest { set; get; }
        public DbSet<CustomerInvoice> CustomerInvoice { set; get; }
        public DbSet<NafathRequest> NafathRequests { set; get; }
        public DbSet<EmailNotification> EmailNotifications { get; set; }
        public DbSet<SmsNotification> SmsNotifications { get; set; }
        public DbSet<LeanAccessToken> LeanAccessTokens { get; set; }
        public DbSet<LeanIbanVerification> LeanIbanVerifications { get; set; }
        public DbSet<DakhleeAccessToken> DakhleeAccessTokens { get; set; }
        public DbSet<MobileVerificationAccessToken> MobileVerificationAccessTokens { get; set; }
        public DbSet<CompanyBeneficiary> CompanyBeneficiaries { get; set; }
        public DbSet<HyperPayAmount> HyperPayAmount { get; set; }
        public DbSet<MobileVerificationClient> MobileVerificationClients { get; set; }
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
            //builder.Entity<YakeenClient>().HasIndex(u => u.ClientId).IsUnique();

            builder.Entity<LeanIbanVerification>()
                .HasIndex(x => new { x.Iban, x.IdentificationNumber })
                .IsUnique();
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

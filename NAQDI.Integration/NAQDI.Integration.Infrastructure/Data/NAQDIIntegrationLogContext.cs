using Microsoft.EntityFrameworkCore;
using CREDIT.Integration.Core.Entities.Logging;
using CREDIT.Integration.Core.Global;

namespace CREDIT.Integration.Infrastructure.Data
{
    public class NAQDIIntegrationLogContext : DbContext
    {
        private readonly GlobalInfo globalInfo;

        public NAQDIIntegrationLogContext(DbContextOptions<NAQDIIntegrationLogContext> options, GlobalInfo globalInfo) : base(options)
        {
            this.globalInfo = globalInfo;
        }

        public DbSet<YakeenIntegration> YakeenIntegrations { get; set; }
        public DbSet<DakhleeIntegration> DakhleeIntegrations { get; set; }
        public DbSet<ElmIntegration> ElmIntegrations { get; set; }
        public DbSet<SimahIntegration> SimahIntegration { get; set; }
        public DbSet<MobileVerificationIntegration> mobileVerificationIntegrations { get; set; }
        public DbSet<NafathIntegration> NafathIntegration { get; set; }
        public DbSet<BlackListIntegration> BlackListIntegration { get; set; }
        public DbSet<SMSIntegeration> SMSIntegrations { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            ApplyModelMapping(builder);
        }
        private void ApplyModelMapping(ModelBuilder builder)
        {
            builder.Entity<YakeenIntegration>().HasKey(p => p.Id);
            builder.Entity<DakhleeIntegration>().HasKey(p => p.Id);
            builder.Entity<NafathIntegration>().HasKey(p => p.Id);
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

        private void BeforeSaveProccess()
        {
            var changes = from e in ChangeTracker.Entries()
                          where e.State != EntityState.Unchanged
                          select e;

            foreach (var change in changes)
            {
                if (change.State == EntityState.Added)
                {
                    if (change.Entity is Log)
                    {
                        ((Log)change.Entity).CreateUser = globalInfo.UserId?? string.Empty;

                        ((Log)change.Entity).CreateDate = DateTime.Now;
                    }

                }
            }
        }

    }

}
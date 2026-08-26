using Microsoft.EntityFrameworkCore;
using CREDIT.AutoLeasing.Core.Entities.Logs.Providers;
using CREDIT.Core.Entities.Logs.Aqar;
using CREDIT.Core.Entities.Logs.Logging;
using CREDIT.Core.Entities.Logs.Providers; 

namespace CREDIT.Infrastructure.Data
{
    public class NaqdiLogContext : DbContext
    {
        //public NaqdiLogContext(DbContextOptions<NaqdiLogContext> options) : base(options)
        //{

        //} 

        public NaqdiLogContext()
        {
        }
        public NaqdiLogContext(DbContextOptions<NaqdiLogContext> options) : base(options)
        {
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Data Source=.;Initial Catalog=NAQDILogDB;Integrated Security=True;Connection Timeout=30;trustservercertificate=true");
            }
        }

        public DbSet<FileLog> FileLogs { get; set; }

        public DbSet<InquiryLog> InquiryLog { get; set; }
        public DbSet<LookupLog> LookupLog { get; set; }
        public DbSet<FundingRequestLog> FundingRequestLog { get; set; }
        public DbSet<AlrajhiIntegration> AlrajhiIntegration { set; get; }
        public DbSet<AlarabiIntegration> AlarabiIntegration { set; get; }
        public DbSet<AlahliIntegration> AlahliIntegration { set; get; }

        public DbSet<FinalApprovalLog> FinalApprovalLog { set; get; }
        public DbSet<ProfileLog> ProfileLog { get; set; }
        public DbSet<PrividerNotificationLog> PrividerNotificationLog { set; get; }
        public DbSet<AccountCreationLog> AccountCreationLog { set; get; }

        public DbSet<SabIntegration> SabIntegration { set; get; }
        public DbSet<SbnIntegration> SbnIntegration { set; get; }
        public DbSet<AlinmaIntegration> AlinmaIntegration { set; get; }
        public DbSet<AlbiladIntegration> AlbiladIntegration { set; get; }
        public DbSet<AljaziraIntegration> AljaziraIntegration { set; get; }
        public DbSet<SayarahIntegration> SayarahIntegration { set; get; }
        public DbSet<WatheqIntegration> WatheqIntegration { set; get; }
        public DbSet<AqarIntegration> AqarIntegration { set; get; }



        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder); 
        }        

    }

}

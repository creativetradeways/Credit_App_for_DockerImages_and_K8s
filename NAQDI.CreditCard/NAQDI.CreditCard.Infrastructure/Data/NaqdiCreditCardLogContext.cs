using Microsoft.EntityFrameworkCore;
using NAQDI.CreditCard.Core.Entities.Logs.Logging;
using NAQDI.CreditCard.Core.Entities.Logs.Providers;

namespace NAQDI.CreditCard.Infrastructure.Data
{
    public class NaqdiCreditCardLogContext : DbContext
    {
        public NaqdiCreditCardLogContext(DbContextOptions<NaqdiCreditCardLogContext> options) : base(options)
        {

        } 
        public DbSet<FileLog> FileLogs { get; set; }
        public DbSet<SmsIntegeration> SmsIntegrations { get; set; }

        public DbSet<InquiryLog> InquiryLog { get; set; }
        public DbSet<LookupLog> LookupLog { get; set; }
        public DbSet<FundingRequestLog> FundingRequestLog { get; set; }
        public DbSet<AlrajhiIntegration> AlrajhiIntegration { set; get; }
        public DbSet<AlarabiIntegration> AlarabiIntegration { set; get; }
        public DbSet<AlahliIntegration> AlahliIntegration { set; get; }

        public DbSet<FinalApprovalLog> FinalApprovalLog { set; get; }
        public DbSet<ProfileLog> ProfileLog { get; set; }

        public DbSet<SabIntegration> SabIntegration { set; get; }
        public DbSet<SbnIntegration> SbnIntegration { set; get; }
        public DbSet<AlinmaIntegration> AlinmaIntegration { set; get; }
        public DbSet<AlbiladIntegration> AlbiladIntegration { set; get; }
        public DbSet<AljaziraIntegration> AljaziraIntegration { set; get; }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder); 
        }        

    }

}

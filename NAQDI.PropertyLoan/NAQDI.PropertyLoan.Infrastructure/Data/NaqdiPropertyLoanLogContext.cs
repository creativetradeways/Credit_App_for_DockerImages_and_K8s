using Microsoft.EntityFrameworkCore;
using NAQDI.PropertyLoan.Core.Entities.Logs.Aqar;
using NAQDI.PropertyLoan.Core.Entities.Logs.Logging;
using NAQDI.PropertyLoan.Core.Entities.Logs.Providers;

namespace NAQDI.PropertyLoan.Infrastructure.Data
{
    public class NaqdiPropertyLoanLogContext : DbContext
    {
        public NaqdiPropertyLoanLogContext(DbContextOptions<NaqdiPropertyLoanLogContext> options) : base(options)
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
        public DbSet<PrividerNotificationLog> PrividerNotificationLog { set; get; }

        public DbSet<AqarIntegration> AqarIntegraionLog { set; get; }


        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder); 
        }        

    }

}

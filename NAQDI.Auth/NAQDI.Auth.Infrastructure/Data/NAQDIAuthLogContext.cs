using Microsoft.EntityFrameworkCore;
using CREDIT.Auth.Core.Entities.Logging;

namespace CREDIT.Auth.Infrastructure.Data
{
    public class NAQDIAuthLogContext : DbContext
    {
        public NAQDIAuthLogContext(DbContextOptions<NAQDIAuthLogContext> options) : base(options)
        {

        }

        public DbSet<UserLog> UserLogs { get; set; }
        public DbSet<AuthenticateLog> AuthenticateLogs { get; set; }
        public DbSet<FileLog> FileLogs { get; set; }
        public DbSet<NotificationLog> NotificationLogs { get; set; }
        public DbSet<CaptchaLog> CaptchaLog { get; set; }
        public DbSet<TicketLog> TicketLog { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            ApplyModelMapping(builder);
        }
        private void ApplyModelMapping(ModelBuilder builder)
        {
            builder.Entity<AuthenticateLog>().HasKey(p => p.Id); 
        }

    }

}

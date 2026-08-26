using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using NAQDI.CreditCard.Core.Entities.Base;
using NAQDI.CreditCard.Core.Entities.CreditCard.Approval;
using NAQDI.CreditCard.Core.Entities.CreditCard.Attachment; 
using NAQDI.CreditCard.Core.Entities.CreditCard.Funding;
using NAQDI.CreditCard.Core.Entities.CreditCard.Inquiry;
using NAQDI.CreditCard.Core.Entities.CreditCard.Lookups;
using NAQDI.CreditCard.Core.Entities.CreditCard.Notifications;
using NAQDI.CreditCard.Core.Entities.CreditCard.Providers;
using NAQDI.CreditCard.Core.Entities.CreditCard.Users; 
using NAQDI.CreditCard.Core.Global;
using NAQDI.CreditCard.Infrastructure.Data.Extensions;

namespace NAQDI.CreditCard.Infrastructure.Data
{
    public class NaqdiCreditCardContext : DbContext
    {
        private readonly GlobalInfo _globalInfo;

        public NaqdiCreditCardContext(DbContextOptions<NaqdiCreditCardContext> options
                        , GlobalInfo globalInfo
            ) : base(options)
        {
            this._globalInfo = globalInfo;
        }


        //lookups
        public DbSet<AttachmentFormat> AttachmentFormat { get; set; }
        public DbSet<BankCode> BankCode { get; set; }
        public DbSet<City> City { get; set; }

        public DbSet<ClientIdType> ClientIdType { get; set; }
        public DbSet<Country> Country { get; set; }
        public DbSet<DwellingType> DwellingType { get; set; }
        public DbSet<Education> Education { get; set; }
        public DbSet<ErrorCode> ErrorCode { get; set; }
        public DbSet<Gender> Gender { get; set; }
        public DbSet<JobSector> JobSectors { get; set; }
        public DbSet<LoanType> LoanType { get; set; }
        public DbSet<Nationality> Nationality { get; set; }
        public DbSet<Occupation> Occupation { get; set; }
        public DbSet<CreditCardsProduct> CreditCardsProduct { get; set; }
        public DbSet<ProductType> ProductType { get; set; }
        public DbSet<SocialStatus> SocialStatus { get; set; }
        public DbSet<FeesType> FeesType { get; set; }

        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<InvoiceFile> InvoiceFiles { get; set; }

        //CreditCard
        public DbSet<InquiryRequest> InquiryRequest { get; set; }
        public DbSet<Provider> Provider { get; set; }
        public DbSet<FundingRequest> FundingRequest { get; set; }
        public DbSet<FundingFees> FundingFees { get; set; }
        public DbSet<FundingRequestAttachment> FundingRequestAttachment { get; set; }
        public DbSet<FundingResponse> FundingResponse { get; set; }
        public DbSet<FundingResponseAttachment> FundingResponseAttachment { get; set; }
        public DbSet<InitialFundingRequest> InitialFundingRequest { get; set; }

        public DbSet<User> User { get; set; }
        public DbSet<ApprovementQueue> ApprovementQueue { get; set; }
        public DbSet<FundingIban> FundingIban { get; set; }      
    
        public DbSet<UserCreditCard> UserCreditCard { get; set; }
        public DbSet<FinalApprovalRequest> FinalApprovalRequest { get; set; }
        public DbSet<FinalApprovalResponse> FinalApprovalResponse { get; set; }
        public DbSet<FinalApprovalRequestAttachment> FinalApprovalRequestAttachment { get; set; } 
        public DbSet<ProviderNotificationCredential> ProviderNotificationCredentials { get; set; }

        public DbSet<AttachmentNotificationRequest> AttachmentNotificationRequest { get; set; }
        public DbSet<AttachmentToUpload> AttachmentToUpload { get; set; }
        public DbSet<UserUploadedAttachment> UserUploadedAttachment { get; set; }
        public DbSet<RequestedProviderAttachment> RequestedProviderAttachment { get; set; }

        public DbSet<SignedLoanContractAttachment> SignedLoanContractAttachments { get; set; }
        public DbSet<Agreement> Agreements { get; set; }
        public DbSet<InitInquiry> InitInquiry { get; set; }
        
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            SetGlobalFilters(builder); 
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
                        ((IAudit)change.Entity).CreateUser = _globalInfo.UserId;
                        ((IAudit)change.Entity).CreateUserName = _globalInfo.UserName;
                        ((IAudit)change.Entity).CreateDate = DateTime.Now;
                    }

                }
                else if (change.State == EntityState.Modified)
                {

                    if (change.Entity is IAudit
                        && ((change.Entity is IFullAudit && !((IFullAudit)change.Entity).IsDeleted) || change.Entity is not IFullAudit))
                    {
                        ((IAudit)change.Entity).UpdateUser = _globalInfo.UserId;
                        ((IAudit)change.Entity).UpdateUserName = _globalInfo.UserName;
                        ((IAudit)change.Entity).UpdateDate = DateTime.Now;
                    }

                    if (change.Entity is IFullAudit && ((IFullAudit)change.Entity).IsDeleted)
                    {
                        ((IFullAudit)change.Entity).DeleteUserId = _globalInfo.UserId;
                    }

                }
                else if (change.State == EntityState.Deleted)
                {

                }
            }
        }
    }
}

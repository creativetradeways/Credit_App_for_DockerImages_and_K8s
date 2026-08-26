using System;
using System.Linq;
using System.Reflection.Emit;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using NAQDI.PropertyLoan.Core.Entities.Aqar;
using NAQDI.PropertyLoan.Core.Entities.Base;
using NAQDI.PropertyLoan.Core.Entities.PropertyLoan.AccountCreation;
using NAQDI.PropertyLoan.Core.Entities.PropertyLoan.Approval;
using NAQDI.PropertyLoan.Core.Entities.PropertyLoan.Attachment;
using NAQDI.PropertyLoan.Core.Entities.PropertyLoan.Funding;
using NAQDI.PropertyLoan.Core.Entities.PropertyLoan.Inquiry;
using NAQDI.PropertyLoan.Core.Entities.PropertyLoan.Lookups;
using NAQDI.PropertyLoan.Core.Entities.PropertyLoan.Notifications;
using NAQDI.PropertyLoan.Core.Entities.PropertyLoan.Providers;
using NAQDI.PropertyLoan.Core.Entities.PropertyLoan.Users;
using NAQDI.PropertyLoan.Core.Entities.Watheq;
using NAQDI.PropertyLoan.Core.Global;
using NAQDI.PropertyLoan.Infrastructure.Data.Extensions;

namespace NAQDI.PropertyLoan.Infrastructure.Data
{
    public class NaqdiPropertyLoanContext : DbContext
    {
        private readonly GlobalInfo _globalInfo;

        public NaqdiPropertyLoanContext(DbContextOptions<NaqdiPropertyLoanContext> options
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
        public DbSet<PropertyLoansProduct> PropertyLoansProduct { get; set; }
        public DbSet<ProductType> ProductType { get; set; }
        public DbSet<SocialStatus> SocialStatus { get; set; }
        public DbSet<InquiryRequest> InquiryRequest { get; set; }
        public DbSet<Provider> Provider { get; set; }
        public DbSet<FundingRequest> FundingRequest { get; set; }
        public DbSet<FundingRequestAttachment> FundingRequestAttachment { get; set; }
        public DbSet<FundingResponse> FundingResponse { get; set; }
        public DbSet<FundingResponseAttachment> FundingResponseAttachment { get; set; }
        public DbSet<InitialFundingRequest> InitialFundingRequest { get; set; }
        public DbSet<AccountCreationRequest> AccountCreationRequest { get; set; }
        public DbSet<AccountCreationResponse> AccountCreationResponse { get; set; }
        public DbSet<AccountActivationNotificationRequest> AccountActivationNotificationRequest { get; set; }
        public DbSet<AccountActivationNotificationResponse> AccountActivationNotificationResponse { get; set; }
        public DbSet<User> User { get; set; }
        public DbSet<ApprovementQueue> ApprovementQueue { get; set; }
        public DbSet<FundingIban> FundingIban { get; set; }
        public DbSet<UserLoan> UserLoan { get; set; }
        public DbSet<FinalApprovalRequest> FinalApprovalRequest { get; set; }
        public DbSet<FinalApprovalResponse> FinalApprovalResponse { get; set; }
        public DbSet<FinalApprovalRequestAttachment> FinalApprovalRequestAttachment { get; set; }
        public DbSet<ProviderNotificationCredential> ProviderNotificationCredentials { get; set; }
        public DbSet<AttachmentNotificationRequest> AttachmentNotificationRequest { get; set; }
        public DbSet<AttachmentToUpload> AttachmentToUpload { get; set; }
        public DbSet<UserUploadedAttachment> UserUploadedAttachment { get; set; }
        public DbSet<RequestedProviderAttachment> RequestedProviderAttachment { get; set; }
        public DbSet<SignedLoanContractAttachment> SignedLoanContractAttachments { get; set; }
        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<InvoiceFile> InvoiceFiles { get; set; }
        public DbSet<AqarRequest> AqarRequest { get; set; }
        public DbSet<AqarResponse> AqarResponse { get; set; }
        public DbSet<AqarDetail> AqarDetail { get; set; }
        public DbSet<PropertyType> PropertyType { get; set; }
        public DbSet<PropertyAge> PropertyAge { get; set; }
        public DbSet<AdditionalInformation> AdditionalInformation { get; set; }
        public DbSet<ContentsOfProperty> ContentsOfProperty { get; set; }
        public DbSet<FixturesAndFittings> FixtureAndFitting { get; set; }
        public DbSet<FeaturesAndAmenities> FeatureAndAmenity { get; set; }
        public DbSet<LocationAndNearby> LocationAndNearby { get; set; }
        public DbSet<AqarProvider> AqarProvider { get; set; }

        public DbSet<WatheqDetail> WatheqDetail { set; get; }
        public DbSet<DeedDetail> DeedDetail { set; get; }
        public DbSet<CourtDetail> CourtDetail { set; get; }
        public DbSet<DeedInfo> DeedInfo { set; get; }
        public DbSet<OwnerDetail> OwnerDetail { set; get; }
        public DbSet<DeedLimitsDetail> DeedLimitsDetail { set; get; }
        public DbSet<RealEstateDetail> RealEstateDetail { set; get; }
        public DbSet<RealEstateBorderDetail> RealEstateBorderDetail { set; get; }
        public DbSet<InitInquiry> InitInquiry { set; get; }
        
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
            builder.Entity<WatheqDetail>().HasOne(x => x.DeedDetails).WithOne(x => x.WatheqDetail);
            builder.Entity<WatheqDetail>().HasOne(x => x.CourtDetails).WithOne(x => x.WatheqDetail);
            builder.Entity<WatheqDetail>().HasOne(x => x.DeedInfo).WithOne(x => x.WatheqDetail);
            builder.Entity<WatheqDetail>().HasOne(x => x.DeedLimitsDetails).WithOne(x => x.WatheqDetail);
            builder.Entity<WatheqDetail>().HasOne(x => x.RealEstateDetails).WithOne(x => x.WatheqDetail);

            builder.Entity<RealEstateDetail>().HasOne(x => x.RealEstateBorderDetails).WithOne(x => x.RealEstateDetail);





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

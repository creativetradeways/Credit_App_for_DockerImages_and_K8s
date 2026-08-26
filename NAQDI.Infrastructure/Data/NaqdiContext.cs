using CREDIT.Core.Entities.AccountCreation;
using CREDIT.Core.Entities.Approval;
using CREDIT.Core.Entities.Attachment;
using CREDIT.Core.Entities.Base;
using CREDIT.Core.Entities.CREDIT.Approval.Credit;
using CREDIT.Core.Entities.CREDIT.Approval.Vehicle;
using CREDIT.Core.Entities.CREDIT.Funding.Credit;
using CREDIT.Core.Entities.CREDIT.Lookups.Credit;
using CREDIT.Core.Entities.CREDIT.Lookups.Property;
using CREDIT.Core.Entities.CREDIT.Lookups.Vehicle;
using CREDIT.Core.Entities.CREDIT.Vehicle;
using CREDIT.Core.Entities.Funding;
using CREDIT.Core.Entities.IBANClarification;
using CREDIT.Core.Entities.Inquiry;
using CREDIT.Core.Entities.Lookups;
using CREDIT.Core.Entities.MainDB.Version;
using CREDIT.Core.Entities.Notifications;
using CREDIT.Core.Entities.NQDI.Integration;
using CREDIT.Core.Entities.Property;
using CREDIT.Core.Entities.Providers;
using CREDIT.Core.Entities.Users;
using CREDIT.Core.Entities.Watheq;
using CREDIT.Core.Global;
using CREDIT.Infrastructure.Data.Extensions;
using Microsoft.EntityFrameworkCore;
using StackExchange.Redis;
using System;
using System.Linq;
using System.Reflection.Emit;
using System.Threading;
using System.Threading.Tasks;



namespace CREDIT.Infrastructure.Data
{
    public class NaqdiContext : DbContext
    {
        private readonly GlobalInfo _globalInfo;

        public NaqdiContext(DbContextOptions<NaqdiContext> options) : base(options)
        {

        }
        public NaqdiContext(DbContextOptions<NaqdiContext> options
                        , GlobalInfo globalInfo
            ) : base(options)
        {
            this._globalInfo = globalInfo;
        }

        //public NaqdiContext()
        //{
        //}
        //public NaqdiContext(DbContextOptions<NaqdiContext> options) : base(options)
        //{
        //} 
        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    if (!optionsBuilder.IsConfigured)
        //    {
        //        optionsBuilder.UseSqlServer("Data Source=.;Initial Catalog=NAQDIDB;Integrated Security=True;Connection Timeout=30;trustservercertificate=true");
        //    }
        //}
        public DbSet<VersionTable> Version { get; set; }
        # region lookups
        public DbSet<AttachmentFormat> AttachmentFormat { get; set; }
        public DbSet<BankCode> BankCode { get; set; }
        public DbSet<City> City { get; set; }

        public DbSet<ClientIdType> ClientIdType { get; set; }
        public DbSet<Country> Country { get; set; }
        public DbSet<DwellingType> DwellingType { get; set; }
        public DbSet<Education> Education { get; set; }
        public DbSet<ResidentialType> ResidentialType { get; set; }
        public DbSet<SecondaryIncomeType> SecondaryIncomeType { get; set; }
        
        public DbSet<ErrorCode> ErrorCode { get; set; }
        public DbSet<Gender> Gender { get; set; }
        public DbSet<JobSector> JobSectors { get; set; }
        public DbSet<LoanType> LoanType { get; set; }
        public DbSet<Nationality> Nationality { get; set; }
        public DbSet<Occupation> Occupation { get; set; }
        public DbSet<PersonalLoansProduct> PersonalLoansProduct { get; set; }
        public DbSet<ProductType> ProductType { get; set; }
        public DbSet<SocialStatus> SocialStatus { get; set; }
        public DbSet<MilitaryJobTitle> MilitaryJobTitle { get; set; }
        #endregion

        //personal

        #region Prv
        public DbSet<ProviderForbiddenCountry> ProviderForbiddenCountry { get; set; }
        public DbSet<Provider> Provider { get; set; }
        public DbSet<CreditAssessment> CreditAssessment { get; set; }
        public DbSet<UserCreditAssessment> UserCreditAssessment { get; set; }
        public DbSet<CreditAssessmentJobSector> CreditAssessmentJobSector { get; set; }
        public DbSet<RacCriteria> RacCriteria { get; set; }
        public DbSet<RacCriteriaVersion> RacCriteriaVersion { get; set; }
        public DbSet<UserRacEvaluation> UserRacEvaluation { get; set; }
        public DbSet<CalculatorSettings> CalculatorSetting { get; set; }
        public DbSet<CalculatorSettingsMilitaryJobTitles> CalculatorSettingsMilitaryJobTitles { get; set; }
        public DbSet<ProviderCommission> ProviderCommission { get; set; }
        public DbSet<CommissionType> CommissionType { get; set; }


        #endregion

        #region Inq

        public DbSet<InquiryRequest> InquiryRequest { get; set; }
        public DbSet<InitInquiry> InitInquiry { get; set; }
        #endregion

        #region Fund
        public DbSet<FundingRequest> FundingRequest { get; set; }
        public DbSet<FundingRequestAttachment> FundingRequestAttachment { get; set; }
        public DbSet<FundingResponse> FundingResponse { get; set; }
        public DbSet<FundingResponseAttachment> FundingResponseAttachment { get; set; }
        public DbSet<InitialFundingRequest> InitialFundingRequest { get; set; }
        #endregion

        public DbSet<AccountCreationRequest> AccountCreationRequest { get; set; }
        public DbSet<AccountCreationResponse> AccountCreationResponse { get; set; }
        public DbSet<AccountActivationNotificationRequest> AccountActivationNotificationRequest { get; set; }
        public DbSet<AccountActivationNotificationResponse> AccountActivationNotificationResponse { get; set; }


        public DbSet<User> User { get; set; }
        public DbSet<FundingIban> FundingIban { get; set; }

        #region Aprv
        public DbSet<ApprovementQueue> ApprovementQueue { get; set; }
        public DbSet<ApprovementRequestUser> ApprovementRequestUser { get; set; }
        public DbSet<UserLoan> UserLoan { get; set; }
        public DbSet<FinalApprovalRequest> FinalApprovalRequest { get; set; }
        public DbSet<FinalApprovalResponse> FinalApprovalResponse { get; set; }
        public DbSet<FinalApprovalRequestAttachment> FinalApprovalRequestAttachment { get; set; }
        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<Agreement> Agreements { get; set; }
        #endregion

        public DbSet<ProviderNotificationCredential> ProviderNotificationCredentials { get; set; }


        public DbSet<AttachmentNotificationRequest> AttachmentNotificationRequest { get; set; }
        public DbSet<AttachmentToUpload> AttachmentToUpload { get; set; }
        public DbSet<UserUploadedAttachment> UserUploadedAttachment { get; set; }
        public DbSet<RequestedProviderAttachment> RequestedProviderAttachment { get; set; }
        public DbSet<SignedLoanContractAttachment> SignedLoanContractAttachments { get; set; }

        public DbSet<InvoiceFile> InvoiceFiles { get; set; }
        public DbSet<IBANClarification> IBANClarification { get; set; }
        public DbSet<UserJourneyView> UserJourneyView { get; set; }

        #region Intg

        public DbSet<YakeenClient> YakeenClients { get; set; }
        public DbSet<DakhleeClient> DakhleeClients { get; set; }
        public DbSet<EmailNotification> EmailNotifications { get; set; }
        public DbSet<SmsNotification> SmsNotifications { get; set; }
        #endregion


        #region Prp
        public DbSet<AdditionalInformation> AdditionalInformation { get; set; }
        public DbSet<AqarDetail> AqarDetail { get; set; }
        public DbSet<AqarProvider> AqarProvider { get; set; }
        public DbSet<AqarRequest> AqarRequest { get; set; }
        public DbSet<AqarResponse> AqarResponse { get; set; }
        public DbSet<ContentsOfProperty> ContentsOfProperty { get; set; }
        public DbSet<CourtDetail> CourtDetails { get; set; }
        public DbSet<DeedDetail> DeedDetails { get; set; }
        public DbSet<DeedInfo> DeedInfo { get; set; }
        public DbSet<DeedLimitsDetail> DeedLimitsDetails { get; set; }
        public DbSet<FeaturesAndAmenities> FeatureAndAmenity { get; set; }
        public DbSet<FixturesAndFittings> FixtureAndFitting { get; set; }

        public DbSet<LocationAndNearby> LocationAndNearby { get; set; }
        public DbSet<OwnerDetail> OwnerDetails { get; set; }
        public DbSet<PropertyAge> PropertyAge { get; set; }
        public DbSet<PropertyLoansProduct> PropertyLoansProduct { get; set; }
        public DbSet<PropertyType> PropertyType { get; set; }
        public DbSet<RealEstateBorderDetail> RealEstateBorderDetails { get; set; }
        public DbSet<RealEstateDetail> RealEstateDetails { get; set; }
        public DbSet<WatheqDetail> WatheqDetails { get; set; }

        #endregion

        #region Crd
        public DbSet<CreditCardsProduct> CreditCardsProduct { get; set; }
        public DbSet<FeesType> FeesType { get; set; }
        public DbSet<FinalApprovalFees> FinalApprovalFees { get; set; }
        public DbSet<FundingFees> FundingFees { get; set; }
        public DbSet<UserCreditCard> UserCreditCard { get; set; }
        #endregion

        #region Vcl
        public DbSet<AdditionalDriver> AdditionalDriver { get; set; }
        public DbSet<Mileage> Mileage { get; set; }
        public DbSet<PriceType> PriceType { get; set; }
        public DbSet<SayarahRequest> SayarahRequest { get; set; }
        public DbSet<SayarahResponse> SayarahResponse { get; set; }
        public DbSet<TransmissionType> TransmissionType { get; set; }
        public DbSet<UserVehcile> UserVehcile { get; set; }
        public DbSet<VehicleBodyType> VehicleBodyType { get; set; }
        public DbSet<VehicleColor> VehicleColor { get; set; }
        public DbSet<VehicleDetail> VehicleDetail { get; set; }
        public DbSet<VehicleEngineSize> VehicleEngineSize { get; set; }
        public DbSet<VehicleIdType> VehicleIdType { get; set; }
        public DbSet<VehicleMaker> VehicleMaker { get; set; }
        public DbSet<VehicleSupplier> VehicleSupplier { get; set; }       
        public DbSet<VehicleMarketPlace> VehicleMarketPlace { get; set; }
        public DbSet<VehicleModel> VehicleModel { get; set; }
        public DbSet<VehicleSpecification> VehicleSpecification { get; set; }
        public DbSet<VehicleSpecificationCode> VehicleSpecificationCode { get; set; }
        public DbSet<VehicleUse> VehicleUse { get; set; }



        public DbSet<MilitaryJobTitleRiaydhBank> MilitaryJobTitleRiaydhBank { get; set; }
        public DbSet<MilitaryJobTitleRiaydhBankMapping> MilitaryJobTitleRiaydhBankMapping { get; set; }
      


        #endregion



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
            builder.Entity<MilitaryJobTitleRiaydhBankMapping>()
            .HasKey(js => new { js.MilitaryJobTitleId, js.MilitaryJobTitleRiaydhBankId});            

            builder.Entity<User>().HasIndex(u => u.ClientId).IsUnique();
            builder.Entity<User>().HasIndex(u => u.Id).IsUnique();
            builder.Entity<User>().HasIndex(u => u.UserName).IsUnique();
            builder.Entity<User>().HasIndex(u => u.Email).IsUnique();
           
            
            builder.Entity<VersionTable>().HasKey(x => x.Id);

            builder.Entity<CreditAssessmentJobSector>().HasKey(o => new { o.CreditAssessmentId, o.JobSectorId });
            builder.Entity<CreditAssessmentMilitaryJobTitles>().HasKey(x => new { x.CreditAssessmentId, x.MilitaryJobTitleId });
            builder.Entity<ProviderForbiddenCountry>().HasKey(o => new { o.ProviderId, o.CountryId });
            
            // RAC Criteria composite unique index (ProviderId + JobSectorId + IsSaudi + ProductTypeId)
            builder.Entity<RacCriteria>()
                .HasIndex(rc => new { rc.ProviderId, rc.JobSectorId, rc.IsSaudi, rc.ProductTypeId })
                //.IsUnique()
                .HasFilter("[IsDeleted] = 0");

            builder.Entity<UserCreditAssessment>()
                .HasOne(uca => uca.CreditAssessment)
                .WithMany()
                .HasForeignKey(uca => uca.CreditAssessmentId)
                .OnDelete(DeleteBehavior.NoAction);


            builder.Entity<CalculatorSettings>(entity =>
            {
                entity.Property(e => e.Pl_FlatRate)
                      .HasColumnType("decimal(18,3)"); // Specify precision and scale

                entity.Property(e => e.Ml_FlatRate)
                     .HasColumnType("decimal(18,3)"); // Specify precision and scale

                entity.Property(e => e.Al_FlatRate)
                     .HasColumnType("decimal(18,3)"); // Specify precision and scale
            });

            builder.Entity<CalculatorSettingsMilitaryJobTitles>().HasKey(x => new { x.CalculatorSettingId, x.MilitaryJobTitleId });

            builder.Entity<UserJourneyView>()
                   .HasNoKey()
                   .ToView("UserJourneyView");
            //builder.Ignore<EmailNotification>();
            //builder.Ignore<SmsNotification>();

            builder.Entity<ApprovementQueue>()
       .Property(q => q.IsPaymentUsedForRequest)
       .HasDefaultValue(true);
            builder.Entity<FundingResponse>()
       .Property(q => q.IsOfferAccepted)
       .HasDefaultValue(true);
            builder.Entity<FundingResponse>()
       .Property(q => q.IsPaymentUsed)
       .HasDefaultValue(true);



            builder.Entity<RacCriteria>()
   .Property(q => q.MilitaryJobTitleId)
   .HasDefaultValue(1);

            // ApprovementRequestUser → Provider
            builder.Entity<ApprovementRequestUser>()
                .HasOne(a => a.Provider)
                .WithMany()
                .HasForeignKey(a => a.ProviderId)
                .OnDelete(DeleteBehavior.NoAction); // 👈 important

       

            // ApprovementRequestUser → ApprovementQueue
            builder.Entity<ApprovementRequestUser>()
                .HasOne(a => a.ApprovementQueue)
                .WithMany()
                .HasForeignKey(a => a.ApprovementQueueId)
                .OnDelete(DeleteBehavior.NoAction);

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
                        if (!string.IsNullOrEmpty(_globalInfo.UserId))
                            ((IAudit)change.Entity).CreateUser = _globalInfo.UserId;
                        if (!string.IsNullOrEmpty(_globalInfo.UserName))
                            ((IAudit)change.Entity).CreateUserName = _globalInfo.UserName;
                        ((IAudit)change.Entity).CreateDate = DateTime.Now;
                    }

                }
                else if (change.State == EntityState.Modified)
                {

                    if (change.Entity is IAudit
                        && ((change.Entity is IFullAudit && !((IFullAudit)change.Entity).IsDeleted) || change.Entity is not IFullAudit))
                    {
                        if (!string.IsNullOrEmpty(_globalInfo.UserId))
                            ((IAudit)change.Entity).UpdateUser = _globalInfo.UserId;
                        if (!string.IsNullOrEmpty(_globalInfo.UserName))
                            ((IAudit)change.Entity).UpdateUserName = _globalInfo.UserName;
                        ((IAudit)change.Entity).UpdateDate = DateTime.Now;
                    }

                    if (change.Entity is IFullAudit && ((IFullAudit)change.Entity).IsDeleted)
                    {
                        if (!string.IsNullOrEmpty(_globalInfo.UserId))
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

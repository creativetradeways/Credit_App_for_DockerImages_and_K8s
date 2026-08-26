using System.Data;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Core.Entities.Approval;
using CREDIT.Core.Entities.Attachment;
using CREDIT.Core.Entities.CREDIT.Lookups.Credit;
using CREDIT.Core.Entities.CREDIT.Lookups.Property;
using CREDIT.Core.Entities.CREDIT.Lookups.Vehicle;
using CREDIT.Core.Entities.IBANClarification;
using CREDIT.Core.Entities.Inquiry;
using CREDIT.Core.Entities.Lookups;
using CREDIT.Core.Entities.MainDB.Version;
using CREDIT.Core.Entities.Notifications;
using CREDIT.Core.Entities.Property;
using CREDIT.Core.Entities.Providers;
using CREDIT.Core.Entities.Watheq;
using CREDIT.Core.Repositories.AccountCreation;
using CREDIT.Core.Repositories.Akar;
using CREDIT.Core.Repositories.Approval;
using CREDIT.Core.Repositories.Base;
using CREDIT.Core.Repositories.Funding;
using CREDIT.Core.Repositories.Inquiry;
using CREDIT.Core.Repositories.Lookups;
using CREDIT.Core.Repositories.Notifications;
using CREDIT.Core.Repositories.Providers;
using CREDIT.Core.Repositories.Sayarah;
using CREDIT.Core.Repositories.Users;

namespace CREDIT.Core.UnitOfWork
{
    public interface IUnitOfWork
    {
        public IRepository<SocialStatus> SocialStatus { get; }
        public IRepository<Education> Education { get; }
        public IRepository<ResidentialType> ResidentialType { get; }
        public IRepository<SecondaryIncomeType> SecondaryIncomeType { get; }

        #region Intg
        public IRepository<EmailNotification> EmailNotification { get; }
        public IRepository<SmsNotification> SmsNotification { get; }
        public IRepository<VersionTable> Version { get; }
        #endregion

        public IProviderForbiddenCountriesRepository ProviderForbiddenCountry { get; }
        public IRepository<Country> Country { get; }
        public IRepository<PersonalLoansProduct> PersonalLoansProduct { get; }
        public IRepository<DwellingType> DwellingType { get; }
        public IRepository<JobSector> JobSector { get; }
       
        public IJobSectorRepository JobSectors { get; }
        public IProductTypeRepository ProductType { get; }
        public IClientIdTypeRepository ClientIdType { get; }
        public IUserRepository User { get; }
        public IInquiryRequestRepository InquiryRequest { get; }
        public IMilitaryJobTitleRepository MilitaryJobTitle { get; }

        #region Prv

        public IProviderRepository Provider { get; }
        public ICreditAssessmentRepository CreditAssessment { get; }
        public IRepository<UserCreditAssessment> UserCreditAssessment { get; }
        public ICreditAssessmentJobSectorRepository CreditAssessmentJobSector { get; }
        public IRacCriteriaRepository RacCriteria { get; }
        public IRacCriteriaVersionRepository RacCriteriaVersion { get; }
        public IUserRacEvaluationRepository UserRacEvaluation { get; }
        public ICalculatorSettingsRepository CalculatorSettings { get; }
        public IRepository<CommissionType> CommissionType { get; }
        public IProviderCommissionRepository ProviderCommission { get; }
        #endregion

        public IFundingRequestRepository FundingRequest { get; }
        public IFundingResponseRepository FundingResponse { get; }
        public IFundingRequestAttachmentRepository FundingRequestAttachment { get; }
        public IFundingResponseAttachmentRepository FundingResponseAttachment { get; }
        public IRepository<UserUploadedAttachment> UserUploadedAttachment { get; }
        public IRepository<ApprovementRequestUser> ApprovementRequestUser { get; }
        public IApprovementQueueRepository ApprovementQueue { get; }

        public IFundingIbanRepository UserIban { get; }
        public IUserLoanRepository UserLoan { get; }
        public IFinalApprovalRequestRepository FinalApprovalRequest { get; }
        public IFinalApprovalResponseRepository FinalApprovalResponse { get; }
        public IInitialFundingRequestRepository InitialFundingRequest { get; }
        public IProviderNotificationCredentialRepository ProviderNotificationCredential { get; }
        public IAttachmentNotificationRequestRepository AttachmentNotificationRequest { get; }
        public IAttachmentToUploadRepository AttachmentToUpload { get; }
        public IRequestedProviderAttachmentRepository RequestedProviderAttachment { get; }
        public ISignedLoanContractAttachmentRepository SignedLoanContractAttachment { get; }
        public IInvoiceRepository Invoice { get; }
        public IAgreementRepository Agreement { get; }
        public IInvoiceFileRepository InvoiceFile { get; }


        #region Vcl
        public IVehicleMakerRepository VehicleMaker { get; }
        public IVehicleModelRepository VehicleModel { get; }
        public IVehicleDetailRepository VehicleDetail { get; }
        public IVehicleSpecificationRepository VehicleSpecificationRepository { get; }
        public ISayarahRequestRepository SayarahRequest { get; }
        public ISayarahResponseRepository SayarahResponse { get; }
        public IRepository<PriceType> PriceType { get; }
        public IRepository<VehicleIdType> VehicleIdType { get; }
        public IRepository<VehicleColor> VehicleColor { get; }
        public IRepository<VehicleBodyType> VehicleBodyType { get; }
        public IRepository<VehicleEngineSize> VehicleEngineSize { get; }
        public IRepository<VehicleUse> VehicleUse { get; }
        public IRepository<TransmissionType> TransmissionType { get; }
        public IRepository<Mileage> Mileage { get; }
        public IRepository<VehicleSpecificationCode> VehicleSpecificationCode { get; }
        public IAdditionalDriverRepository AdditionalDriver { get; }

        #endregion

        public IAccountCreationRequestRepository AccountCreationRequest { get; set; }
        public IAccountCreationResponseRepository AccountCreationResponse { get; set; }
        public IAccountActivationNotificationRequestRepository AccountActivationNotificationRequest { get; set; }
        public IAccountActivationNotificationResponseRepository AccountActivationNotificationResponse { get; set; }
        public IRepository<IBANClarification> IBANClarification { get; }
        public INationalityRepository Nationality { get; }
        public IRepository<InitInquiry> InitInquiry { get; }
        public IRepository<CreditCardsProduct> CreditCardsProduct { get; }
        public IFundingFeesRepository FundingFees { get; }
        public IUserCreditCardRepository UserCreditCard { get; }
        public IRepository<FeesType> FeesType { get; }
        public IUserVehcileRepository UserVehcile { get; }

        #region prp
        public IAqarDetailRepository AqarDetail { get; set; }
        public IAqarRequestRepository AqarRequest { get; set; }
        public IAqarResponseRepository AqarResponse { get; set; }
        public IRepository<AqarProvider> AqarProvider { set; get; }
        public IRepository<WatheqDetail> WatheqDetail { set; get; }
        public IRepository<DeedDetail> DeedDetails { set; get; }
        public IRepository<CourtDetail> CourtDetails { set; get; }
        public IRepository<DeedInfo> DeedInfo { set; get; }
        public IRepository<OwnerDetail> OwnerDetail { set; get; }
        public IRepository<DeedLimitsDetail> DeedLimitsDetail { set; get; }
        public IRepository<RealEstateDetail> RealEstateDetail { set; get; }
        public IRepository<RealEstateBorderDetail> RealEstateBorderDetail { set; get; }
        public IRepository<PropertyType> PropertyType { set; get; }
        public IRepository<PropertyLoansProduct> PropertyLoansProduct { set; get; }
        public IRepository<City> City { set; get; }
        #endregion

        Task<int> CompleteAsync(CancellationToken token);

        void BeginTran();

        void CommitTran();

        void RollbackTran();

        object GetRepositoryByName(string name);

    }
}

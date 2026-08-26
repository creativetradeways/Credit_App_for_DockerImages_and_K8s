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
using CREDIT.Core.Enum;
using CREDIT.Core.Global;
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
using CREDIT.Core.UnitOfWork;
using CREDIT.Infrastructure.Data;
using System;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Infrastructure.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly NaqdiContext Context;
		
		#region Intg

		public IRepository<EmailNotification> EmailNotification { get; }
		public IRepository<SmsNotification> SmsNotification { get; }

        #endregion

        public IProviderForbiddenCountriesRepository ProviderForbiddenCountry { get; }

        #region Lkp
        public IRepository<SocialStatus> SocialStatus { get; }
        public IRepository<Education> Education { get; }
        public IRepository<ResidentialType> ResidentialType { get; }
        public IRepository<SecondaryIncomeType> SecondaryIncomeType { get; }

        public IRepository<Country> Country { get; }
		public IRepository<PersonalLoansProduct> PersonalLoansProduct { get; }

		public IRepository<DwellingType> DwellingType { get; }
		public IRepository<JobSector> JobSector { get; }

		//public IRepository<MilitaryJobTitle> MilitaryJobTitle { get; }
		public IJobSectorRepository JobSectors { get; }
		public IProductTypeRepository ProductType { get; }
		public IClientIdTypeRepository ClientIdType { get; }
        public IMilitaryJobTitleRepository MilitaryJobTitle { get; }

        #endregion

        public IUserRepository User { get; }
        public IInquiryRequestRepository InquiryRequest { get; }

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
        public IApprovementQueueRepository ApprovementQueue { get; }
        public IFundingIbanRepository UserIban { get; }
        public IUserLoanRepository UserLoan { get; }
        public IFinalApprovalRequestRepository FinalApprovalRequest { get; }
        public IFinalApprovalResponseRepository FinalApprovalResponse { get; }
        public IFinalApprovalRequestAttachmentRepository FinalApprovalRequestAttachment { get; }
        public IProviderNotificationCredentialRepository ProviderNotificationCredential { get; }
        public IInitialFundingRequestRepository InitialFundingRequest { get; }
        public IAttachmentNotificationRequestRepository AttachmentNotificationRequest { get; }
        public IAttachmentToUploadRepository AttachmentToUpload { get; }
        public IRepository<UserUploadedAttachment> UserUploadedAttachment { get; }
        public IRequestedProviderAttachmentRepository RequestedProviderAttachment { get; }
        public ISignedLoanContractAttachmentRepository SignedLoanContractAttachment { get; }
        public IAccountCreationRequestRepository AccountCreationRequest { get; set; }
        public IAccountCreationResponseRepository AccountCreationResponse { get; set; }
        public IAccountActivationNotificationRequestRepository AccountActivationNotificationRequest { get; set; }
        public IAccountActivationNotificationResponseRepository AccountActivationNotificationResponse { get; set; }
        public IAgreementRepository Agreement { get; set; }
        public IRepository<InitInquiry> InitInquiry { get; }

        public IInvoiceRepository Invoice { get; }
        public IInvoiceFileRepository InvoiceFile { get; }
        public IRepository<IBANClarification> IBANClarification { get; }
        public INationalityRepository Nationality { get; }
        public IRepository<CreditCardsProduct> CreditCardsProduct { get; }
        public IUserCreditCardRepository UserCreditCard { get; }
        public IRepository<FeesType> FeesType { get; }
        public IFundingFeesRepository FundingFees { get; }
        public IRepository<ApprovementRequestUser> ApprovementRequestUser { get; }
        public IRepository<VersionTable> Version { get; }
        #region Prp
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
        public IRepository<City> City { set; get; }
        public IRepository<PropertyLoansProduct> PropertyLoansProduct { get; set; }

        #endregion

        #region Vcl
        public IVehicleMakerRepository VehicleMaker { get; }
        public IVehicleModelRepository VehicleModel { get; }
        public IVehicleDetailRepository VehicleDetail { get; }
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
        public IVehicleSpecificationRepository VehicleSpecificationRepository { get; }
        public IAdditionalDriverRepository AdditionalDriver { get; }
        public IUserVehcileRepository UserVehcile { get; }
        #endregion

        public UnitOfWork(NaqdiContext context

            , IProviderForbiddenCountriesRepository ProviderForbiddenCountry
            , IRepository<SocialStatus> SocialStatus
            , IRepository<Education> Education
			, IRepository<ResidentialType> ResidentialType        
            , IRepository<SecondaryIncomeType> SecondaryIncomeType
            , IRepository<Country> Country
			, IRepository<PersonalLoansProduct> personalLoansProduct
			, IUserRepository user
			, IInquiryRequestRepository inquiryRequest
			, IRepository<JobSector> jobSector
			, IProviderRepository provider
			, ICreditAssessmentRepository creditAssessment
            , IRepository<UserCreditAssessment> UserCreditAssessment
			, IRacCriteriaRepository racCriteria
			, IRacCriteriaVersionRepository racCriteriaVersion
			, IUserRacEvaluationRepository userRacEvaluation
            , IFundingRequestRepository fundingRequest
			, IFundingResponseRepository fundingResponse
			, IFundingRequestAttachmentRepository fundingRequestAttachment
			, IFundingResponseAttachmentRepository fundingResponseAttachment
			, IApprovementQueueRepository approvementQueue
			, IFundingIbanRepository userIban
			, IUserLoanRepository userLoan
			, IFinalApprovalResponseRepository finalApprovalResponse
			, IFinalApprovalRequestAttachmentRepository finalApprovalRequestAttachment
			, IInitialFundingRequestRepository initialFundingRequest
			, IProviderNotificationCredentialRepository providerNotificationCredential
			, IRepository<DwellingType> dwellingType
			, IFinalApprovalRequestRepository finalApprovalRequest
			, IAttachmentNotificationRequestRepository attachmentNotificationRequest
			, IAttachmentToUploadRepository attachmentToUpload
			, IRepository<UserUploadedAttachment> userUploadedAttachment
			, IRequestedProviderAttachmentRepository requestedProviderAttachment
			, ISignedLoanContractAttachmentRepository SignedLoanContractAttachment
			, IAccountCreationRequestRepository AccountCreationRequest
			, IAccountCreationResponseRepository AccountCreationResponse
			, IAccountActivationNotificationRequestRepository AccountActivationNotificationRequest
			, IAccountActivationNotificationResponseRepository AccountActivationNotificationResponse
			, IInvoiceRepository invoiceRepository
			, IInvoiceFileRepository invoiceFileRepository
			, IRepository<IBANClarification> IBANClarification
			, IAgreementRepository agreement
			, INationalityRepository nationality
			, IRepository<InitInquiry> initInquiry
			, IRepository<CreditCardsProduct> creditCardsProduct
			, IUserCreditCardRepository userCreditCard
			, IRepository<FeesType> feesType
			, IFundingFeesRepository fundingFees
			, IVehicleMakerRepository vehicleMaker
			, IVehicleModelRepository vehicleModel
			, IVehicleDetailRepository vehicleDetail
			, ISayarahRequestRepository sayarahRequest
			, ISayarahResponseRepository sayarahResponse
			//, IInvoiceRepository invoice
			, IInvoiceFileRepository invoiceFile
			, IRepository<PriceType> priceType
			, IRepository<VehicleIdType> vehicleIdType
			, IRepository<VehicleColor> vehicleColor
			, IRepository<VehicleBodyType> vehicleBodyType
			, IRepository<VehicleEngineSize> vehicleEngineSize
			, IRepository<VehicleUse> vehicleUse
			, IRepository<TransmissionType> transmissionType
			, IRepository<Mileage> mileage
			, IRepository<VehicleSpecificationCode> vehicleSpecificationCode
			, IVehicleSpecificationRepository vehicleSpecificationRepository
			, IAdditionalDriverRepository additionalDriver
			, IUserVehcileRepository userVehcile
			, IAqarDetailRepository aqarDetail
			, IAqarRequestRepository aqarRequest
			, IAqarResponseRepository aqarResponse
			, IRepository<AqarProvider> aqarProvider
			, IRepository<City> city
			, IRepository<PropertyType> propertyType
			, IRepository<WatheqDetail> watheqDetail
			, IRepository<DeedDetail> deedDetails
			, IRepository<CourtDetail> courtDetails
			, IRepository<DeedInfo> deedInfo
			, IRepository<OwnerDetail> ownerDetails
			, IRepository<DeedLimitsDetail> deedLimitsDetails
			, IRepository<RealEstateDetail> realEstateDetails
			, IRepository<RealEstateBorderDetail> realEstateBorderDetail
			, IRepository<PropertyLoansProduct> propertyLoansProduct
			, IJobSectorRepository jobSectors
			, IProductTypeRepository productType
			, IClientIdTypeRepository clientIdType
			, ICreditAssessmentJobSectorRepository creditAssessmentJobSector
            , ICalculatorSettingsRepository calculatorSettings
			, IMilitaryJobTitleRepository militaryJobTitle
            , IRepository<EmailNotification> emailNotification
            , IRepository<SmsNotification> smsNotification
			, IRepository<CommissionType> commissionType
			//, IRepository<Invoice> invoice
            , IProviderCommissionRepository providerCommission
			, IRepository<ApprovementRequestUser> ApprovementRequestUser
            , IRepository<VersionTable> Version
            )
		{
			Context = context;

			this.SocialStatus = SocialStatus;
			this.Education = Education;
			this.ResidentialType = ResidentialType;
			this.SecondaryIncomeType = SecondaryIncomeType;

            this.ProviderForbiddenCountry = ProviderForbiddenCountry;
            this.Country = Country;
			//this.Invoice = invoiceRepository;
			this.InvoiceFile = invoiceFileRepository;
			this.PersonalLoansProduct = personalLoansProduct;
			this.User = user;
			this.InquiryRequest = inquiryRequest;
			this.JobSector = jobSector;
			this.JobSectors = jobSectors;
			this.Provider = provider;
			this.CreditAssessment = creditAssessment;
			this.UserCreditAssessment = UserCreditAssessment;
			this.RacCriteria = racCriteria;
			this.RacCriteriaVersion = racCriteriaVersion;
			this.UserRacEvaluation = userRacEvaluation;
            this.ProductType = productType;
			this.ClientIdType = clientIdType;

			this.FundingResponseAttachment = fundingResponseAttachment;
			this.FundingResponse = fundingResponse;
			this.FundingRequest = fundingRequest;
			this.FundingRequestAttachment = fundingRequestAttachment;

			this.ApprovementQueue = approvementQueue;
			this.UserIban = userIban;
			this.UserLoan = userLoan;
			this.FinalApprovalResponse = finalApprovalResponse;
			this.FinalApprovalRequestAttachment = finalApprovalRequestAttachment;
			this.InitialFundingRequest = initialFundingRequest;
			this.ProviderNotificationCredential = providerNotificationCredential;
			this.DwellingType = dwellingType;
			this.FinalApprovalRequest = finalApprovalRequest;
			this.AttachmentNotificationRequest = attachmentNotificationRequest;
			this.AttachmentToUpload = attachmentToUpload;
			this.UserUploadedAttachment = userUploadedAttachment;
			this.RequestedProviderAttachment = requestedProviderAttachment;
			this.SignedLoanContractAttachment = SignedLoanContractAttachment;
			this.AccountCreationRequest = AccountCreationRequest;
			this.AccountCreationResponse = AccountCreationResponse;
			this.AccountActivationNotificationRequest = AccountActivationNotificationRequest;
			this.AccountActivationNotificationResponse = AccountActivationNotificationResponse;
			this.IBANClarification = IBANClarification;
			this.Agreement = agreement;
			this.Nationality = nationality;
			this.InitInquiry = initInquiry;
			this.PropertyLoansProduct = propertyLoansProduct;

			this.CreditCardsProduct = creditCardsProduct;
			this.UserCreditCard = userCreditCard;
			this.FeesType = feesType;
			this.FundingFees = fundingFees;


			this.VehicleMaker = vehicleMaker;
			this.VehicleModel = vehicleModel;
			this.SayarahRequest = sayarahRequest;
			this.SayarahResponse = sayarahResponse;
			this.VehicleDetail = vehicleDetail;
			this.SignedLoanContractAttachment = SignedLoanContractAttachment;
			//this.Invoice = invoice;
			this.InvoiceFile = invoiceFile;
			this.PriceType = PriceType;
			this.VehicleIdType = vehicleIdType;
			this.VehicleColor = vehicleColor;
			this.VehicleBodyType = vehicleBodyType;
			this.VehicleEngineSize = vehicleEngineSize;
			this.VehicleUse = vehicleUse;
			this.TransmissionType = transmissionType;
			this.Mileage = mileage;
			this.VehicleSpecificationCode = vehicleSpecificationCode;
			this.VehicleSpecificationRepository = vehicleSpecificationRepository;
			this.UserVehcile = userVehcile;

			#region Prp
			this.AqarDetail = aqarDetail;
			this.AqarRequest = aqarRequest;
			this.AqarResponse = aqarResponse;
			this.AqarProvider = aqarProvider;
			this.City = city;
			this.PropertyType = propertyType;
			this.WatheqDetail = watheqDetail;
			this.DeedDetails = deedDetails;
			this.CourtDetails = courtDetails;
			this.DeedInfo = deedInfo;
			this.OwnerDetail = ownerDetails;
			this.DeedLimitsDetail = deedLimitsDetails;
			this.RealEstateDetail = realEstateDetails;
			this.RealEstateBorderDetail = realEstateBorderDetail;
			#endregion

			#region Vcl
			this.VehicleMaker = vehicleMaker;
			this.VehicleModel = vehicleModel;
			this.SayarahRequest = sayarahRequest;
			this.SayarahResponse = sayarahResponse;
			this.VehicleDetail = vehicleDetail;
			this.SignedLoanContractAttachment = SignedLoanContractAttachment;
			this.InvoiceFile = invoiceFile;
			this.PriceType = PriceType;
			this.VehicleIdType = vehicleIdType;
			this.VehicleColor = vehicleColor;
			this.VehicleBodyType = vehicleBodyType;
			this.VehicleEngineSize = vehicleEngineSize;
			this.VehicleUse = vehicleUse;
			this.TransmissionType = transmissionType;
			this.Mileage = mileage;
			this.VehicleSpecificationCode = vehicleSpecificationCode;
			this.VehicleSpecificationRepository = vehicleSpecificationRepository;
			this.Nationality = nationality;
			this.CreditAssessmentJobSector = creditAssessmentJobSector;
			this.CalculatorSettings = calculatorSettings;
            this.MilitaryJobTitle = militaryJobTitle;
			this.AdditionalDriver = additionalDriver;
            #endregion

            this.EmailNotification = emailNotification;
            this.SmsNotification = smsNotification;
            this.ProviderCommission = providerCommission;
			this.CommissionType = commissionType;
            this.Invoice = invoiceRepository;
			this.ApprovementRequestUser = ApprovementRequestUser;
			this.Version = Version;
        }


		public async Task<int> CompleteAsync(CancellationToken token)
        {
            try
            {
                return await Context.SaveChangesAsync(token);
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, ex.ToString());

                RollbackTran();
                throw ex;
            }

        }

        public object GetRepositoryByName(string name)
        {
            Type type = GetType();
            PropertyInfo info = type.GetProperty(name);
            if (info == null)
                throw new AppException(ExceptionEnum.PropertyNotAccess, name, type.FullName);
            //type.FullName, String.Format("A property called {0} can't be accessed for type {1}.", name));

            return info.GetValue(this, null);
        }

        public void BeginTran()
        {
            Context.Database.BeginTransaction();
        }

        public void CommitTran()
        {
            Context.Database.CommitTransaction();
        }

        public void RollbackTran()
        {
            var transaction = Context.Database.CurrentTransaction;
            if (transaction != null)
                Context.Database.RollbackTransaction();
        }
        

    }
}

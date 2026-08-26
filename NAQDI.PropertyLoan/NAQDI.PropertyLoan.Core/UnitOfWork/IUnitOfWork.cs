using System.Threading.Tasks;
using NAQDI.Core.Entities.PropertyLoan.AccountCreation;
using NAQDI.Core.Entities.PropertyLoan.Attachment;
using NAQDI.Core.Entities.PropertyLoan.Lookups;
using NAQDI.Core.Entities.PropertyLoan.Notifications;
using NAQDI.Core.Entities.PropertyLoan.Providers;
using NAQDI.Core.Repositories.Base;
using NAQDI.Core.Repositories.PropertyLoan.Aqar;
using NAQDI.Core.Repositories.PropertyLoan;
using NAQDI.Core.Repositories.PropertyLoan.AccountCreation;
using NAQDI.Core.Repositories.PropertyLoan.Approval;
using NAQDI.Core.Repositories.PropertyLoan.Funding;
using NAQDI.Core.Repositories.PropertyLoan.Inquiry;
using NAQDI.Core.Repositories.PropertyLoan.Lookups;
using NAQDI.Core.Repositories.PropertyLoan.Notifications;
using NAQDI.Core.Repositories.PropertyLoan.Users;
using NAQDI.Core.Entities.Aqar;
using NAQDI.Core.Entities.Watheq;
using NAQDI.Core.Entities.PropertyLoan.Inquiry;

namespace NAQDI.Core.UnitOfWork
{
    public interface IUnitOfWork
    {
        public IRepository<PropertyLoansProduct> PropertyLoansProduct { get; }
        public IRepository<DwellingType> DwellingType { get; }
        public IRepository<JobSector> JobSector { get; }
        public IRepository<City> City { get; }
        public IRepository<PropertyType> PropertyType { get; }

        public IUserRepository User { get; }
        public IInquiryRequestRepository InquiryRequest { get; }
        public IRepository<Provider> Provider { get; }
        public IFundingRequestRepository FundingRequest { get; }
        public IFundingResponseRepository FundingResponse { get; }
        public IFundingRequestAttachmentRepository FundingRequestAttachment { get; }
        public IFundingResponseAttachmentRepository FundingResponseAttachment { get; }
        public IRepository<UserUploadedAttachment> UserUploadedAttachment { get; }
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
        public IInvoiceFileRepository InvoiceFile { get; }



        public IAccountCreationRequestRepository AccountCreationRequest { get; set; }
        public IAccountCreationResponseRepository AccountCreationResponse { get; set; }
        public IAccountActivationNotificationRequestRepository AccountActivationNotificationRequest { get; set; }
        public IAccountActivationNotificationResponseRepository AccountActivationNotificationResponse { get; set; }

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
        public IRepository<InitInquiry> InitInquiry { set; get; }

        Task<int> CompleteAsync();

        void BeginTran();

        void CommitTran();

        void RollbackTran();

        object GetRepositoryByName(string name);
    }
}

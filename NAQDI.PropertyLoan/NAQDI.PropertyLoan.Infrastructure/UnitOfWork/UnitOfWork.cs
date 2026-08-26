using System;
using System.Reflection;
using System.Threading.Tasks;
using NAQDI.PropertyLoan.Core.Entities.PropertyLoan;
using NAQDI.PropertyLoan.Core.Enum;
using NAQDI.PropertyLoan.Core.Global;
using NAQDI.PropertyLoan.Core.Repositories.Base;
using NAQDI.PropertyLoan.Core.Repositories.PropertyLoan;
using NAQDI.PropertyLoan.Core.UnitOfWork;
using NAQDI.PropertyLoan.Infrastructure.Data;
using NAQDI.PropertyLoan.Core.Entities.PropertyLoan.Providers;
using NAQDI.PropertyLoan.Core.Entities.PropertyLoan.Lookups;
using NAQDI.PropertyLoan.Core.Repositories.PropertyLoan.Inquiry;
using NAQDI.PropertyLoan.Core.Repositories.PropertyLoan.Funding;
using NAQDI.PropertyLoan.Core.Repositories.PropertyLoan.Approval;
using NAQDI.PropertyLoan.Core.Repositories.PropertyLoan.Users;
using NAQDI.PropertyLoan.Core.Repositories.PropertyLoan.Lookups;
using NAQDI.PropertyLoan.Core.Repositories.PropertyLoan.Notifications;
using NAQDI.PropertyLoan.Core.Entities.PropertyLoan.Notifications;
using NAQDI.PropertyLoan.Core.Entities.PropertyLoan.Attachment;
using NAQDI.PropertyLoan.Core.Repositories.PropertyLoan.AccountCreation;
using NAQDI.AutoLeasing.Infrastructure.Repositories.AutoLeasing.Sayarah;
using NAQDI.PropertyLoan.Core.Repositories.PropertyLoan.Aqar;
using NAQDI.PropertyLoan.Core.Entities.Aqar;
using NAQDI.PropertyLoan.Core.Entities.Watheq;
using NAQDI.PropertyLoan.Core.Entities.PropertyLoan.Inquiry;

namespace NAQDI.PropertyLoan.Infrastructure.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly NaqdiPropertyLoanContext Context;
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
        public IInvoiceRepository Invoice { get; }
        public IInvoiceFileRepository InvoiceFile { get; }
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

        public UnitOfWork(NaqdiPropertyLoanContext context

            , IRepository<PropertyLoansProduct> PropertyLoansProduct
            , IUserRepository user
            , IInquiryRequestRepository inquiryRequest
            , IRepository<JobSector> jobSector
            , IRepository<Provider> provider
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
            , IRepository<InitInquiry> initInquiry)
        {
            Context = context;
            this.Invoice = invoiceRepository;
            this.InvoiceFile = invoiceFileRepository;
            this.PropertyLoansProduct = PropertyLoansProduct;
            this.User = user;
            this.InquiryRequest = inquiryRequest;
            this.JobSector = jobSector;
            this.Provider = provider;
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
            this.InitInquiry = initInquiry;
        }


        public async Task<int> CompleteAsync()
        {
            try
            {
                return await Context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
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

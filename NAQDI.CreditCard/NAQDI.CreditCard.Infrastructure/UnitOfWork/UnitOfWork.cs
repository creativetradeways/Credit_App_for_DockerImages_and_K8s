using Microsoft.EntityFrameworkCore;
using NAQDI.CreditCard.Core.Entities.CreditCard.Attachment;
using NAQDI.CreditCard.Core.Entities.CreditCard.Inquiry;
using NAQDI.CreditCard.Core.Entities.CreditCard.Lookups;
using NAQDI.CreditCard.Core.Entities.CreditCard.Providers;
using NAQDI.CreditCard.Core.Enum;
using NAQDI.CreditCard.Core.Global;
using NAQDI.CreditCard.Core.Repositories.Base;
using NAQDI.CreditCard.Core.Repositories.CreditCard.Approval;
using NAQDI.CreditCard.Core.Repositories.CreditCard.Funding;
using NAQDI.CreditCard.Core.Repositories.CreditCard.Inquiry;
using NAQDI.CreditCard.Core.Repositories.CreditCard.Notifications;
using NAQDI.CreditCard.Core.Repositories.CreditCard.Users;
using NAQDI.CreditCard.Core.UnitOfWork;
using NAQDI.CreditCard.Infrastructure.Data;
using System;
using System.Data;
using System.Reflection;
using System.Threading.Tasks;

namespace NAQDI.CreditCard.Infrastructure.UnitOfWork
{
	public class UnitOfWork : IUnitOfWork
	{
		private readonly NaqdiCreditCardContext Context;
		public IRepository<CreditCardsProduct> CreditCardsProduct { get; }
		public IRepository<DwellingType> DwellingType { get; }
		public IRepository<JobSector> JobSector { get; }
		public IUserRepository User { get; }
		public IInquiryRequestRepository InquiryRequest { get; }
		public IRepository<Provider> Provider { get; }

		public IFundingRequestRepository FundingRequest { get; }
		public IFundingResponseRepository FundingResponse { get; }
		public IFundingRequestAttachmentRepository FundingRequestAttachment { get; }
		public IFundingResponseAttachmentRepository FundingResponseAttachment { get; }

		public IApprovementQueueRepository ApprovementQueue { get; }
		public IUserCreditCardRepository UserCreditCard { get; }
		public IFinalApprovalRequestRepository FinalApprovalRequest { get; }
		public IFinalApprovalResponseRepository FinalApprovalResponse { get; }
		public IFinalApprovalRequestAttachmentRepository FinalApprovalRequestAttachment { get; }

		public IProviderNotificationCredentialRepository ProviderNotificationCredential { get; }

		public IInitialFundingRequestRepository InitialFundingRequest { get; }

		public IAttachmentNotificationRequestRepository AttachmentNotificationRequest { get; }
		public IAttachmentToUploadRepository AttachmentToUpload { get; }

		public IRepository<UserUploadedAttachment> UserUploadedAttachment { get; }
		public IRequestedProviderAttachmentRepository RequestedProviderAttachment { get; }

		public IRepository<FeesType> FeesType { get; }
		public IRepository<InitInquiry> InitInquiry { get; }
        
        public IFundingFeesRepository FundingFees { get; }
		public IInvoiceRepository Invoice { get; }
		public IInvoiceFileRepository InvoiceFile { get; }


		public ISignedLoanContractAttachmentRepository SignedLoanContractAttachment { get; }
        public IAgreementRepository Agreement { get; }
        public INationalityRepository Nationality { get; }
        public UnitOfWork(NaqdiCreditCardContext context
			, IRepository<CreditCardsProduct> CreditCardsProduct
			, IUserRepository user
			, IInquiryRequestRepository inquiryRequest
			, IRepository<JobSector> jobSector
			, IRepository<Provider> provider
			, IFundingRequestRepository fundingRequest
			, IFundingResponseRepository fundingResponse
			, IFundingRequestAttachmentRepository fundingRequestAttachment
			, IFundingResponseAttachmentRepository fundingResponseAttachment
			, IApprovementQueueRepository approvementQueue
			, IUserCreditCardRepository userCreditCard
			, IFinalApprovalResponseRepository finalApprovalResponse
			, IFinalApprovalRequestAttachmentRepository finalApprovalRequestAttachment
			, IInitialFundingRequestRepository initialFundingRequest
			, IProviderNotificationCredentialRepository providerNotificationCredential
			, IRepository<DwellingType> dwellingType,
			IFinalApprovalRequestRepository finalApprovalRequest,
			IAttachmentNotificationRequestRepository attachmentNotificationRequest,
			IAttachmentToUploadRepository attachmentToUpload,
			IRepository<UserUploadedAttachment> userUploadedAttachment,
			IRequestedProviderAttachmentRepository requestedProviderAttachment,
			IRepository<FeesType> feesType,
			IFundingFeesRepository fundingFee,
			ISignedLoanContractAttachmentRepository SignedLoanContractAttachment, 
			IInvoiceRepository invoice,
			IInvoiceFileRepository invoiceFile,
			IAgreementRepository agreement,
			INationalityRepository nationality,
			IRepository<InitInquiry> initInquiry
            )
		{
			Context = context;
			this.Invoice = invoice;
			this.InvoiceFile = invoiceFile;
			this.CreditCardsProduct = CreditCardsProduct;
			this.User = user;
			this.InquiryRequest = inquiryRequest;
			this.JobSector = jobSector;
			this.Provider = provider;
			this.FundingResponseAttachment = fundingResponseAttachment;
			this.FundingResponse = fundingResponse;
			this.FundingRequest = fundingRequest;
			this.FundingRequestAttachment = fundingRequestAttachment;

			this.ApprovementQueue = approvementQueue;
			this.UserCreditCard = userCreditCard;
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

			this.FeesType = feesType;
			this.FundingFees = fundingFee;
			this.SignedLoanContractAttachment = SignedLoanContractAttachment;
			this.Agreement = agreement;
			this.Nationality= nationality;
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
		public async Task<DataTable> ExecStoredProcedure(string query, params object[] parameters)
		{
			using (var command = Context.Database.GetDbConnection().CreateCommand())
			{
				command.CommandText = query;
				command.CommandType = CommandType.StoredProcedure;
				foreach (var parameter in parameters)
				{
					command.Parameters.Add(parameter);
				}
				Context.Database.OpenConnection();
				using (var result = await command.ExecuteReaderAsync())
				{
					var dataTable = new DataTable();
					dataTable.Load(result);
					return dataTable;
				}
			}
		}

	}
}

using Microsoft.EntityFrameworkCore;
using NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Attachment;
using NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Inquiry;
using NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Lookups;
using NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Providers;
using NAQDI.AutoLeasing.Core.Enum;
using NAQDI.AutoLeasing.Core.Global;
using NAQDI.AutoLeasing.Core.Repositories.AutoLeasing.Approval;
using NAQDI.AutoLeasing.Core.Repositories.AutoLeasing.Funding;
using NAQDI.AutoLeasing.Core.Repositories.AutoLeasing.Inquiry;
using NAQDI.AutoLeasing.Core.Repositories.AutoLeasing.Lookups;
using NAQDI.AutoLeasing.Core.Repositories.AutoLeasing.Notifications;
using NAQDI.AutoLeasing.Core.Repositories.AutoLeasing.Sayarah;
using NAQDI.AutoLeasing.Core.Repositories.AutoLeasing.Users;
using NAQDI.AutoLeasing.Core.Repositories.Base;
using NAQDI.AutoLeasing.Core.UnitOfWork;
using NAQDI.AutoLeasing.Infrastructure.Data;
using System;
using System.Data;
using System.Reflection;
using System.Threading.Tasks;

namespace NAQDI.AutoLeasing.Infrastructure.UnitOfWork
{
	public class UnitOfWork : IUnitOfWork
	{
		private readonly NaqdiAutoLeasingContext Context;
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
		public IUserVehcileRepository UserVehcile { get; }
		public IFinalApprovalRequestRepository FinalApprovalRequest { get; }
		public IFinalApprovalResponseRepository FinalApprovalResponse { get; }
		public IFinalApprovalRequestAttachmentRepository FinalApprovalRequestAttachment { get; }

		public IProviderNotificationCredentialRepository ProviderNotificationCredential { get; }

		public IInitialFundingRequestRepository InitialFundingRequest { get; }

		public IAttachmentNotificationRequestRepository AttachmentNotificationRequest { get; }
		public IAttachmentToUploadRepository AttachmentToUpload { get; }

		public IRepository<UserUploadedAttachment> UserUploadedAttachment { get; }
		public IRequestedProviderAttachmentRepository RequestedProviderAttachment { get; }

		public IVehicleMakerRepository VehicleMaker { get; }
		public IVehicleModelRepository VehicleModel { get; }


		public IVehicleDetailRepository VehicleDetail { get; }
		public ISayarahRequestRepository SayarahRequest { get; }
		public ISayarahResponseRepository SayarahResponse { get; }


		public IInvoiceRepository Invoice { get; }
		public IInvoiceFileRepository InvoiceFile { get; }
		public ISignedLoanContractAttachmentRepository SignedLoanContractAttachment { get; }

		public IRepository<PriceType> PriceType { get; }
		public IRepository<VehicleIdType> VehicleIdType { get; }
		public IRepository<VehicleColor> VehicleColor { get; }
		public IRepository<VehicleBodyType> VehicleBodyType { get; }
		public IRepository<VehicleEngineSize> VehicleEngineSize { get; }
		public IRepository<VehicleUse> VehicleUse { get; }
		public IRepository<TransmissionType> TransmissionType { get; }
		public IRepository<Mileage> Mileage { get; }
		public IRepository<VehicleSpecificationCode> VehicleSpecificationCode { get; }
		public IRepository<InitInquiry> InitInquiry { get; }
        
        public IVehicleSpecificationRepository VehicleSpecificationRepository { get; }
		public IAdditionalDriverRepository AdditionalDriver { get; }
        public IAgreementRepository Agreement { get; }
        public INationalityRepository Nationality { get; }
        public UnitOfWork(NaqdiAutoLeasingContext context
					, IUserRepository user
					, IInquiryRequestRepository inquiryRequest
					, IRepository<JobSector> jobSector
					, IRepository<Provider> provider
					, IFundingRequestRepository fundingRequest
					, IFundingResponseRepository fundingResponse
					, IFundingRequestAttachmentRepository fundingRequestAttachment
					, IFundingResponseAttachmentRepository fundingResponseAttachment
					, IApprovementQueueRepository approvementQueue
					, IUserVehcileRepository userVehcile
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
					IVehicleMakerRepository vehicleMaker,
					IVehicleModelRepository vehicleModel,
					IVehicleDetailRepository vehicleDetail,
					ISayarahRequestRepository sayarahRequest,
					ISayarahResponseRepository sayarahResponse,
					ISignedLoanContractAttachmentRepository SignedLoanContractAttachment,
					IInvoiceRepository invoice,
					IInvoiceFileRepository invoiceFile,
					IRepository<PriceType> priceType,
					IRepository<VehicleIdType> vehicleIdType,
					IRepository<VehicleColor> vehicleColor,
					IRepository<VehicleBodyType> vehicleBodyType,
					IRepository<VehicleEngineSize> vehicleEngineSize,
					IRepository<VehicleUse> vehicleUse,
					IRepository<TransmissionType> transmissionType,
					IRepository<Mileage> mileage,
					IRepository<VehicleSpecificationCode> vehicleSpecificationCode,
					IVehicleSpecificationRepository vehicleSpecificationRepository,
					IAdditionalDriverRepository additionalDriver,
                    IAgreementRepository agreement,
                    INationalityRepository nationality,
                    IRepository<InitInquiry> initInquiry
            )
		{
			Context = context;
			this.User = user;
			this.AdditionalDriver = additionalDriver;
			this.InquiryRequest = inquiryRequest;
			this.JobSector = jobSector;
			this.Provider = provider;
			this.FundingResponseAttachment = fundingResponseAttachment;
			this.FundingResponse = fundingResponse;
			this.FundingRequest = fundingRequest;
			this.FundingRequestAttachment = fundingRequestAttachment;

			this.ApprovementQueue = approvementQueue;
			this.UserVehcile = userVehcile;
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
			this.Agreement = agreement;
			this.VehicleMaker = vehicleMaker;
			this.VehicleModel = vehicleModel;
			this.SayarahRequest = sayarahRequest;
			this.SayarahResponse = sayarahResponse;
			this.VehicleDetail = vehicleDetail;
			this.SignedLoanContractAttachment = SignedLoanContractAttachment;
			this.Invoice = invoice;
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

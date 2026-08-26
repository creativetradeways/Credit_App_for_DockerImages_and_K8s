using NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Attachment;
using NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Inquiry;
using NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Lookups;
using NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Providers;
using NAQDI.AutoLeasing.Core.Repositories.AutoLeasing.Approval;
using NAQDI.AutoLeasing.Core.Repositories.AutoLeasing.Funding;
using NAQDI.AutoLeasing.Core.Repositories.AutoLeasing.Inquiry;
using NAQDI.AutoLeasing.Core.Repositories.AutoLeasing.Lookups;
using NAQDI.AutoLeasing.Core.Repositories.AutoLeasing.Notifications;
using NAQDI.AutoLeasing.Core.Repositories.AutoLeasing.Sayarah;
using NAQDI.AutoLeasing.Core.Repositories.AutoLeasing.Users;
using NAQDI.AutoLeasing.Core.Repositories.Base;
using System.Data;
using System.Threading.Tasks;

namespace NAQDI.AutoLeasing.Core.UnitOfWork
{
	public interface IUnitOfWork
	{
		public IRepository<DwellingType> DwellingType { get; }
		public IRepository<JobSector> JobSector { get; }
		public IUserRepository User { get; }
		public IInquiryRequestRepository InquiryRequest { get; }
		public IRepository<Provider> Provider { get; }
		public IFundingRequestRepository FundingRequest { get; }
		public IFundingResponseRepository FundingResponse { get; }

		public IFundingRequestAttachmentRepository FundingRequestAttachment { get; }
		public IFundingResponseAttachmentRepository FundingResponseAttachment { get; }
		public IRepository<UserUploadedAttachment> UserUploadedAttachment { get; }
		public IApprovementQueueRepository ApprovementQueue { get; }
		public IUserVehcileRepository UserVehcile { get; }
		public IFinalApprovalRequestRepository FinalApprovalRequest { get; }
		public IFinalApprovalResponseRepository FinalApprovalResponse { get; }

		public IInitialFundingRequestRepository InitialFundingRequest { get; }

		public IProviderNotificationCredentialRepository ProviderNotificationCredential { get; }


		public IAttachmentNotificationRequestRepository AttachmentNotificationRequest { get; }
		public IAttachmentToUploadRepository AttachmentToUpload { get; }

		public IRequestedProviderAttachmentRepository RequestedProviderAttachment { get; }

		public IVehicleMakerRepository VehicleMaker { get; }
		public IVehicleModelRepository VehicleModel { get; }

		public IVehicleDetailRepository VehicleDetail { get; }
		public IVehicleSpecificationRepository VehicleSpecificationRepository { get; }

		public ISayarahRequestRepository SayarahRequest { get; }
		public ISayarahResponseRepository SayarahResponse { get; }
		public ISignedLoanContractAttachmentRepository SignedLoanContractAttachment { get; }
		public IInvoiceRepository Invoice { get; }
		public IInvoiceFileRepository InvoiceFile { get; }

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

        public IAdditionalDriverRepository AdditionalDriver { get; }
        public IAgreementRepository Agreement { get; }
        public INationalityRepository Nationality { get; }
		
		Task<int> CompleteAsync();

		void BeginTran();

		void CommitTran();

		void RollbackTran();

		object GetRepositoryByName(string name);
		Task<DataTable> ExecStoredProcedure(string query, params object[] parameters);

	}
}

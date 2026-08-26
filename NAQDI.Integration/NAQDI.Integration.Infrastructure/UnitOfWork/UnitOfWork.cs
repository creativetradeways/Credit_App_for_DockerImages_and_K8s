using System.Reflection;
using CREDIT.Integration.Core.Global;
using CREDIT.Integration.Core.Repositories.Base;
using CREDIT.Integration.Core.UnitOfWork;
using CREDIT.Integration.Infrastructure.Data;
using CREDIT.Integration.Core.Repositories.Integration.Yakeen;
using CREDIT.Integration.Core.Repositories.Integration.Elm;
using CREDIT.Integration.Core.Repositories.Integration.Dakhlee;
using CREDIT.Integration.Core.Enum;
using CREDIT.Integration.Core.Repositories.Integration.Simah;
using CREDIT.Integration.Core.Repositories.Integration.Nafath;
using CREDIT.Integration.Core.Entities.Integeration.Notification;
using CREDIT.Integration.Core.Repositories.Integration.Lean;
using CREDIT.Integration.Core.Entities.Integeration.HyperPay;
using CREDIT.Core.Repositories.Approval;
using CREDIT.Integration.Core.Repositories.Integration.HyperPay;


namespace CREDIT.Integration.Infrastructure.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly NAQDIIntegrationContext context;
        public IYakeenAddressRepository YakeenAddress { get; }
        public IYakeenClientRepository YakeenClient { get; }
        public IDakhleeClientRepository DakhleeClient { get; }
        public ISimahClientRepository SimahClient { get; }
        public IYakeenTokenRepository YakeenToken { get; }
        public ISimahTokenRepository SimahToken { get; }
        public IMobileVerificationRepository MobileVerificationClient { get; }
        public INafathRequestRepository NafathRequest { get; }
        public IBlackListServiceRequestRepository BlackListServiceRequest { get; }
        public ILeanTokenRepository LeanToken { get; }
        public ILeanIbanVerificationRepository LeanIbanVerification { get; }
        public IDakhleeTokenRepository DakhleeToken { get; }
        public IMobileVerificationTokenRepository MobileVerificationToken { get; }
        public IRepository<EmailNotification> EmailNotification { get; }
        public IRepository<SmsNotification> SmsNotification { get; }
        public IRepository<CompanyBeneficiary> CompanyBeneficiary { get; }
        public ICustomerInvoiceRepository CustomerInvoice { get; }
        public IRepository<HyperPayAmount> HyperPayAmount { get; }
        public UnitOfWork(NAQDIIntegrationContext _context
			, IYakeenAddressRepository YakeenAddress
			, IYakeenClientRepository YakeenClient
			, IDakhleeClientRepository DakhleeClient
			, IYakeenTokenRepository yakeenToken
			, IMobileVerificationRepository ElmClient
			, ISimahClientRepository simahClient
			, INafathRequestRepository nafathRequest
			, ISimahTokenRepository simahToken
			, IBlackListServiceRequestRepository blackListServiceRequest
			, IRepository<EmailNotification> emailNotification
			, IRepository<SmsNotification> smsNotification
            , ILeanTokenRepository leanToken
            , ILeanIbanVerificationRepository leanIbanVerification
            , IDakhleeTokenRepository dakhleeToken
            , IMobileVerificationTokenRepository mobileVerificationToken
            , IRepository<CompanyBeneficiary> companyBeneficiary
            , IRepository<HyperPayAmount> hyperPayAmount
            , ICustomerInvoiceRepository customerInvoice)
		{
			this.NafathRequest = nafathRequest;
			context = _context;
			this.YakeenClient = YakeenClient;
			this.YakeenAddress = YakeenAddress;
			this.DakhleeClient = DakhleeClient;
			this.YakeenToken = yakeenToken;
			this.MobileVerificationClient = ElmClient;
			this.SimahClient = simahClient;
			this.SimahToken = simahToken;
			this.BlackListServiceRequest = blackListServiceRequest;
			this.EmailNotification = emailNotification;
			this.SmsNotification = smsNotification;
			this.LeanToken = leanToken;
			this.LeanIbanVerification = leanIbanVerification;
			this.DakhleeToken = dakhleeToken;
			this.MobileVerificationToken = mobileVerificationToken;
            this.CompanyBeneficiary = companyBeneficiary;
            this.HyperPayAmount = hyperPayAmount;
            this.CustomerInvoice = customerInvoice;

        }

		public async Task<int> CompleteAsync(CancellationToken token)
        {
            try
            {
                return await context.SaveChangesAsync(token);
            }
            catch (Exception ex)
            {
                RollbackTran();
                Serilog.Log.Error(ex, ex.ToString());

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
            context.Database.BeginTransaction();
        }

        public void CommitTran()
        {
            context.Database.CommitTransaction();
        }

        public void RollbackTran()
        {
            var transaction = context.Database.CurrentTransaction;
            if (transaction != null)
                context.Database.RollbackTransaction();
        }
    }
}

using CREDIT.Core.Repositories.Approval;
using CREDIT.Infrastructure.Migrations;
using CREDIT.Integration.Core.Entities.Integeration.HyperPay;
using CREDIT.Integration.Core.Entities.Integeration.Notification;
using CREDIT.Integration.Core.Repositories.Base;
using CREDIT.Integration.Core.Repositories.Integration.Dakhlee;
using CREDIT.Integration.Core.Repositories.Integration.Elm;
using CREDIT.Integration.Core.Repositories.Integration.HyperPay;
using CREDIT.Integration.Core.Repositories.Integration.Lean;
using CREDIT.Integration.Core.Repositories.Integration.Nafath;
using CREDIT.Integration.Core.Repositories.Integration.Simah;
using CREDIT.Integration.Core.Repositories.Integration.Yakeen;

namespace CREDIT.Integration.Core.UnitOfWork
{
    public interface IUnitOfWork
    {
        IYakeenAddressRepository YakeenAddress { get; }
        IYakeenClientRepository YakeenClient { get; }
        IDakhleeClientRepository DakhleeClient { get; }
        IYakeenTokenRepository YakeenToken { get; }
        ISimahTokenRepository SimahToken { get; }
        IMobileVerificationRepository MobileVerificationClient { get; }
        ISimahClientRepository SimahClient { get; }
        INafathRequestRepository NafathRequest { get; }
        IBlackListServiceRequestRepository BlackListServiceRequest { get; }
        ILeanTokenRepository LeanToken { get; }
        ILeanIbanVerificationRepository LeanIbanVerification { get; }
        IDakhleeTokenRepository DakhleeToken { get; }
        IMobileVerificationTokenRepository MobileVerificationToken { get; }
        ICustomerInvoiceRepository CustomerInvoice { get; }
        public IRepository<EmailNotification> EmailNotification { get; }
        public IRepository<SmsNotification> SmsNotification { get; }
        public IRepository<CompanyBeneficiary> CompanyBeneficiary { get; }
        public IRepository<HyperPayAmount> HyperPayAmount { get; }
        Task<int> CompleteAsync(CancellationToken token);

        void BeginTran();

        void CommitTran();

        void RollbackTran();

        object GetRepositoryByName(string name);
    }
}

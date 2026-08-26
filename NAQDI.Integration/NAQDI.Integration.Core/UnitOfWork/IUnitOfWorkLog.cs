using System.Threading;
using System.Threading.Tasks;
using CREDIT.Integration.Core.Entities.Logging;
using CREDIT.Integration.Core.Repositories.Base;

namespace CREDIT.Integration.Core.UnitOfWork
{
    public interface IUnitOfWorkLog
    {
        IRepositoryLog<YakeenIntegration> YakeenIntegration { get; }
        IRepositoryLog<DakhleeIntegration> DakhleeIntegration { get; }
        IRepositoryLog<ElmIntegration> ElmIntegration { get; }
        IRepositoryLog<SimahIntegration> SimahIntegration { get; }
        IRepositoryLog<MobileVerificationIntegration> MobileVerificationIntegration { get; }
        IRepositoryLog<SMSIntegeration> SMSIntegration { get; }
        IRepositoryLog<NafathIntegration> NafathIntegration { get; }
        IRepositoryLog<BlackListIntegration> BlackListIntegration { get; }

        void BeginTran();
        Task<int> CompleteAsync(CancellationToken token);
        void CommitTran();
        object GetRepositoryByName(string name);
    }
}

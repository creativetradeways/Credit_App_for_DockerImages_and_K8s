using System.Threading;
using System.Threading.Tasks;
using CREDIT.AutoLeasing.Core.Entities.Logs.Providers;
using CREDIT.Core.Entities.Logs.Aqar;
using CREDIT.Core.Entities.Logs.Logging;
using CREDIT.Core.Entities.Logs.Providers; 
using CREDIT. Core.Repositories.Base;
 

namespace CREDIT. Core.UnitOfWork
{
    public interface IUnitOfWorkLog
    { 
        IRepositoryLog<FileLog> FileLog { get; }
        IRepositoryLog<SmsLog> SmsLog { get; }         
        IRepositoryLog<InquiryLog> InquiryLog { get; }
        IRepositoryLog<LookupLog> LookupLog { get; }
        IRepositoryLog<FundingRequestLog> FundingRequestLog { get; }
        IRepositoryLog<AlrajhiIntegration> AlrajhiIntegration { get; }
        IRepositoryLog<AlarabiIntegration> AlarabiIntegration { get; }
        IRepositoryLog<AlahliIntegration> AlahliIntegration { get; }

        IRepositoryLog<FinalApprovalLog> FinalApprovalLog { get; }
        IRepositoryLog<ProfileLog> ProfileLog { get; }
        IRepositoryLog<PrividerNotificationLog> PrividerNotificationLog { get; }
        IRepositoryLog<AccountCreationLog> AccountCreationLog { get; }

        IRepositoryLog<SbnIntegration> SbnIntegration { get; }
        IRepositoryLog<SabIntegration> SabIntegration { get; }
        IRepositoryLog<AljaziraIntegration> AljaziraIntegration { get; }
        IRepositoryLog<AlbiladIntegration> AlbiladIntegration { get; }
        IRepositoryLog<AlinmaIntegration> AlinmaIntegration { get; }
        IRepositoryLog<SayarahIntegration> SayarahIntegration { get; }
        IRepositoryLog<AqarIntegration> AqarIntegrationLog { get; }
        IRepositoryLog<WatheqIntegration> WatheqIntegrationLoq { get; }
        void BeginTran();
        Task<int> CompleteAsync(CancellationToken token);
        void CommitTran();
        object GetRepositoryByName(string name);
    }
}

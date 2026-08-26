using System.Threading.Tasks;
using NAQDI.Core.Entities.Logs.Aqar;
using NAQDI.Core.Entities.Logs.Logging;
using NAQDI.Core.Entities.Logs.Providers;
using NAQDI.Core.Repositories.Base;
 

namespace NAQDI.Core.UnitOfWork
{
    public interface IUnitOfWorkLog
    { 
        IRepositoryLog<FileLog> FileLog { get; }
        IRepositoryLog<SmsLog> SmsLog { get; }         
        IRepositoryLog<SmsIntegeration> SmsIntegration { get; }
        IRepositoryLog<InquiryLog> InquiryLog { get; }
        IRepositoryLog<LookupLog> LookupLog { get; }
        IRepositoryLog<FundingRequestLog> FundingRequestLog { get; }
        IRepositoryLog<AlrajhiIntegration> AlrajhiIntegration { get; }
        IRepositoryLog<AlarabiIntegration> AlarabiIntegration { get; }
        IRepositoryLog<AlahliIntegration> AlahliIntegration { get; }

        IRepositoryLog<FinalApprovalLog> FinalApprovalLog { get; }
        IRepositoryLog<ProfileLog> ProfileLog { get; }
        IRepositoryLog<PrividerNotificationLog> PrividerNotificationLog { get; }
        IRepositoryLog<AqarIntegration> AqarIntegrationLog { get; }
        IRepositoryLog<WatheqIntegration> WatheqIntegrationLoq { get; }


        void BeginTran();
        Task<int> CompleteAsync();
        void CommitTran();
        object GetRepositoryByName(string name);
    }
}

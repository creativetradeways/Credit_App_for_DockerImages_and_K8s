using System.Threading.Tasks;
using NAQDI.AutoLeasing.Core.Entities.Logs.Logging;
using NAQDI.AutoLeasing.Core.Entities.Logs.Providers;
using NAQDI.AutoLeasing.Core.Repositories.Base; 
using NAQDI.AutoLeasing.Core.Entities.Logs.Sayarah;

namespace NAQDI.AutoLeasing.Core.UnitOfWork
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

        IRepositoryLog<SbnIntegration> SbnIntegration { get; }
        IRepositoryLog<SabIntegration> SabIntegration { get; }
        IRepositoryLog<AljaziraIntegration> AljaziraIntegration { get; }
        IRepositoryLog<AlbiladIntegration> AlbiladIntegration { get; }
        IRepositoryLog<AlinmaIntegration> AlinmaIntegration { get; }


        IRepositoryLog<FinalApprovalLog> FinalApprovalLog { get; }
        IRepositoryLog<ProfileLog> ProfileLog { get; }
        IRepositoryLog<SayarahIntegration> SayarahIntegration { get; }
        IRepositoryLog<PrividerNotificationLog> PrividerNotificationLog { get; }
        void BeginTran();
        Task<int> CompleteAsync();
        void CommitTran();
        object GetRepositoryByName(string name);
    }
}

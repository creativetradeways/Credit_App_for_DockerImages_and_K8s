using System;
using System.Reflection;
using System.Threading.Tasks;
using NAQDI.AutoLeasing.Core.Entities.Logs.Logging;
using NAQDI.AutoLeasing.Core.Entities.Logs.Providers;
using NAQDI.AutoLeasing.Core.Entities.Logs.Sayarah;
using NAQDI.AutoLeasing.Core.Repositories.Base;
using NAQDI.AutoLeasing.Core.UnitOfWork;
using NAQDI.AutoLeasing.Infrastructure.Data;


namespace NAQDI.AutoLeasing.Infrastructure.UnitOfWork
{
    public class UnitOfWorkLog : IUnitOfWorkLog
    {
        private readonly NaqdiAutoLeasingLogContext _context;
        public IRepositoryLog<FileLog> FileLog { get; }
        public IRepositoryLog<SmsLog> SmsLog { get; }
        public IRepositoryLog<SmsIntegeration> SmsIntegration { get; }

        public IRepositoryLog<InquiryLog> InquiryLog { get; }
        public IRepositoryLog<LookupLog> LookupLog { get; }
        public IRepositoryLog<FundingRequestLog> FundingRequestLog { get; }
        public IRepositoryLog<AlrajhiIntegration> AlrajhiIntegration { get; }
        public IRepositoryLog<AlarabiIntegration> AlarabiIntegration { get; }
        public IRepositoryLog<AlahliIntegration> AlahliIntegration { get; }
        public IRepositoryLog<FinalApprovalLog> FinalApprovalLog { get; }

        public IRepositoryLog<ProfileLog> ProfileLog { get; }

        public IRepositoryLog<SayarahIntegration> SayarahIntegration { get; }
        public IRepositoryLog<PrividerNotificationLog> PrividerNotificationLog { get; }

        public IRepositoryLog<SbnIntegration> SbnIntegration { get; }

        public IRepositoryLog<SabIntegration> SabIntegration { get; }

        public IRepositoryLog<AljaziraIntegration> AljaziraIntegration { get; }

        public IRepositoryLog<AlbiladIntegration> AlbiladIntegration { get; }

        public IRepositoryLog<AlinmaIntegration> AlinmaIntegration { get; }

        public UnitOfWorkLog(NaqdiAutoLeasingLogContext context
            , IRepositoryLog<FileLog> fileLog
            , IRepositoryLog<SmsLog> smsLog
            , IRepositoryLog<SmsIntegeration> smsIntegration
            , IRepositoryLog<InquiryLog> inquiryLog
            , IRepositoryLog<LookupLog> lookupLog
            , IRepositoryLog<FundingRequestLog> fundingLog
            , IRepositoryLog<AlrajhiIntegration> alrajhiRequestLog
            , IRepositoryLog<FinalApprovalLog> finalApprovalLog
            , IRepositoryLog<ProfileLog> profileLog
            , IRepositoryLog<AlarabiIntegration> alarabiIntegration
            , IRepositoryLog<AlahliIntegration> alahliIntegration
            , IRepositoryLog<SayarahIntegration> sayarahIntegration
            , IRepositoryLog<PrividerNotificationLog> prividerNotificationLog
            , IRepositoryLog<SbnIntegration> sbnIntegration
            , IRepositoryLog<SabIntegration> sabIntegration
            , IRepositoryLog<AljaziraIntegration> aljaziraIntegration
            , IRepositoryLog<AlbiladIntegration> albiladIntegration
            , IRepositoryLog<AlinmaIntegration> alinmaIntegration
            )
        {
            this._context = context;
            this.FileLog = fileLog;
            this.SmsLog = smsLog;
            this.SmsIntegration = smsIntegration;
            this.InquiryLog = inquiryLog;
            this.LookupLog = lookupLog;
            this.FundingRequestLog = fundingLog;
            this.AlrajhiIntegration = alrajhiRequestLog;
            this.FinalApprovalLog = finalApprovalLog;
            this.ProfileLog = profileLog;
            this.AlahliIntegration = alahliIntegration;
            this.AlarabiIntegration = alarabiIntegration;

            this.AlinmaIntegration = alinmaIntegration;
            this.SabIntegration = sabIntegration;
            this.SbnIntegration= sbnIntegration;
            this.AlbiladIntegration= albiladIntegration;
            this.AljaziraIntegration = aljaziraIntegration; 

            PrividerNotificationLog = prividerNotificationLog;
        }

        public void BeginTran()
        {
            _context.Database.BeginTransaction();

        }


        public async Task<int> CompleteAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void CommitTran()
        {
            _context.Database.CommitTransaction();
        }

        public object GetRepositoryByName(string name)
        {
            Type type = GetType();
            PropertyInfo info = type.GetProperty(name);
            if (info == null)
                throw new Exception(String.Format(
                  "A property called {0} can't be accessed for type {1}.",
                  name, type.FullName));

            var value = info.GetValue(this, null);

            // value = Convert.ChangeType(value, type);

            return value;
        }


    }
}

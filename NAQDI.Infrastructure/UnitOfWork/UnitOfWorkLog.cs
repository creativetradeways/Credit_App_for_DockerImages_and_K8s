using System;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.AutoLeasing.Core.Entities.Logs.Providers;
using CREDIT.Core.Entities.Logs.Aqar;
using CREDIT.Core.Entities.Logs.Logging;
using CREDIT.Core.Entities.Logs.Providers; 
using CREDIT.Core.Repositories.Base;
using CREDIT.Core.UnitOfWork;
using CREDIT.Infrastructure.Data;


namespace CREDIT.Infrastructure.UnitOfWork
{
    public class UnitOfWorkLog : IUnitOfWorkLog
    {
        private readonly NaqdiLogContext _context;
        public IRepositoryLog<FileLog> FileLog { get; }
        public IRepositoryLog<SmsLog> SmsLog { get; }

        public IRepositoryLog<InquiryLog> InquiryLog { get; }
        public IRepositoryLog<LookupLog> LookupLog { get; }
        public IRepositoryLog<FundingRequestLog> FundingRequestLog { get; }
        public IRepositoryLog<AlrajhiIntegration> AlrajhiIntegration { get; }
        public IRepositoryLog<AlarabiIntegration> AlarabiIntegration { get; }
        public IRepositoryLog<AlahliIntegration> AlahliIntegration { get; }
        public IRepositoryLog<FinalApprovalLog> FinalApprovalLog { get; }

        public IRepositoryLog<ProfileLog> ProfileLog { get; }
        public IRepositoryLog<PrividerNotificationLog> PrividerNotificationLog { get; }
        public IRepositoryLog<AccountCreationLog> AccountCreationLog { get; }
        public IRepositoryLog<SbnIntegration> SbnIntegration { get; }
        public IRepositoryLog<SabIntegration> SabIntegration { get; }
        public IRepositoryLog<AljaziraIntegration> AljaziraIntegration { get; }
        public IRepositoryLog<AlbiladIntegration> AlbiladIntegration { get; }
        public IRepositoryLog<AlinmaIntegration> AlinmaIntegration { get; }
        public IRepositoryLog<SayarahIntegration> SayarahIntegration { get; }

        public IRepositoryLog<AqarIntegration> AqarIntegrationLog { get; }

        public IRepositoryLog<WatheqIntegration> WatheqIntegrationLoq { get; }

        public UnitOfWorkLog(NaqdiLogContext context
            , IRepositoryLog<FileLog> fileLog
            , IRepositoryLog<SmsLog> smsLog
            , IRepositoryLog<InquiryLog> inquiryLog
            , IRepositoryLog<LookupLog> lookupLog
            , IRepositoryLog<FundingRequestLog> fundingLog
            , IRepositoryLog<AlrajhiIntegration> alrajhiRequestLog
            , IRepositoryLog<FinalApprovalLog> finalApprovalLog
            , IRepositoryLog<ProfileLog> profileLog
            , IRepositoryLog<AlarabiIntegration> alarabiIntegration
            , IRepositoryLog<AlahliIntegration> alahliIntegration
            , IRepositoryLog<PrividerNotificationLog> PrividerNotificationLog
            , IRepositoryLog<AccountCreationLog> AccountCreationLog
            , IRepositoryLog<SbnIntegration> sbnIntegration
            , IRepositoryLog<SabIntegration> sabIntegration
            , IRepositoryLog<AljaziraIntegration> aljaziraIntegration
            , IRepositoryLog<AlbiladIntegration> albiladIntegration
            , IRepositoryLog<AlinmaIntegration> alinmaIntegration
            , IRepositoryLog<SayarahIntegration> sayarahIntegration
            , IRepositoryLog<AqarIntegration> aqarIntegrationLog
            , IRepositoryLog<WatheqIntegration> watheqIntegrationLoq

          )
        {
            this._context = context;
            this.FileLog = fileLog;
            this.SmsLog = smsLog;
            this.InquiryLog = inquiryLog;
            this.LookupLog = lookupLog;
            this.FundingRequestLog = fundingLog;
            this.AlrajhiIntegration = alrajhiRequestLog;
            this.FinalApprovalLog = finalApprovalLog;
            this.ProfileLog = profileLog;
            this.AlahliIntegration =alahliIntegration;
            this.AlarabiIntegration = alarabiIntegration;
            this.PrividerNotificationLog = PrividerNotificationLog;
            this.AccountCreationLog = AccountCreationLog;
            this.AlinmaIntegration = alinmaIntegration;
            this.SabIntegration = sabIntegration;
            this.SbnIntegration = sbnIntegration;
            this.AlbiladIntegration = albiladIntegration;
            this.AljaziraIntegration = aljaziraIntegration;
            this.SayarahIntegration = sayarahIntegration;
            this.AqarIntegrationLog = aqarIntegrationLog;
            this.WatheqIntegrationLoq = watheqIntegrationLoq;

        }

        public void BeginTran()
        {
            _context.Database.BeginTransaction();

        }


        public async Task<int> CompleteAsync(CancellationToken token)
        {
            return await _context.SaveChangesAsync(token);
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

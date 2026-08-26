using System;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Integration.Core.Entities.Logging;
using CREDIT.Integration.Core.Repositories.Base;
using CREDIT.Integration.Core.UnitOfWork;
using CREDIT.Integration.Infrastructure.Data;

namespace CREDIT.Integration.Infrastructure.UnitOfWork
{
    public class UnitOfWorkLog : IUnitOfWorkLog
    {
        private readonly NAQDIIntegrationLogContext context;    
        public IRepositoryLog<YakeenIntegration> YakeenIntegration { get; }
        public IRepositoryLog<DakhleeIntegration> DakhleeIntegration { get; }
        public IRepositoryLog<ElmIntegration> ElmIntegration { get; }
        public IRepositoryLog<SimahIntegration> SimahIntegration { get; }
        public IRepositoryLog<MobileVerificationIntegration> MobileVerificationIntegration { get; }
        public IRepositoryLog<NafathIntegration> NafathIntegration { get; }
        public IRepositoryLog<BlackListIntegration> BlackListIntegration { get; }

        public IRepositoryLog<SMSIntegeration> SMSIntegration { get; }
        public UnitOfWorkLog(NAQDIIntegrationLogContext _context
            , IRepositoryLog<YakeenIntegration> YakeenIntegration
            , IRepositoryLog<DakhleeIntegration> DakhleeIntegration
            , IRepositoryLog<ElmIntegration> ElmIntegration
            , IRepositoryLog<SimahIntegration> simahIntegration
            , IRepositoryLog<MobileVerificationIntegration> mobileVerficationIntegration,
            IRepositoryLog<NafathIntegration> nafathIntegration,
             IRepositoryLog<BlackListIntegration> blackListIntegration,
             IRepositoryLog<SMSIntegeration> sMSIntegration
            )
        {
            context = _context;

            this.NafathIntegration = nafathIntegration;
            this.YakeenIntegration = YakeenIntegration;
            this.DakhleeIntegration = DakhleeIntegration;           
            this.ElmIntegration = ElmIntegration;
            this.SimahIntegration = simahIntegration;
            this.MobileVerificationIntegration = mobileVerficationIntegration;
            this.BlackListIntegration = blackListIntegration;
            this.SMSIntegration = sMSIntegration;
        }

        public void BeginTran()
        {
            context.Database.BeginTransaction();
            
        }


        public async Task<int> CompleteAsync(CancellationToken token)
        {
            return await context.SaveChangesAsync(token);
        }

        public void CommitTran()
        {
            context.Database.CommitTransaction();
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

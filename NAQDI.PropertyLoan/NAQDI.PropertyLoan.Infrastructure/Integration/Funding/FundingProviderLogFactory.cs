using System;
using NAQDI.PropertyLoan.Core.Entities.Logs.Providers;
using NAQDI.PropertyLoan.Core.Entities.PropertyLoan.Providers;
using NAQDI.PropertyLoan.Core.Helpers;
using NAQDI.PropertyLoan.Core.Inegration.Funding;
using NAQDI.PropertyLoan.Core.UnitOfWork;

namespace NAQDI.PropertyLoan.Infrastructure.Integration.Funding
{
    public class FundingProviderLogFactory : IFundingProviderLogFactory
    {
        private readonly IUtilities _utilities;
        private readonly IUnitOfWorkLog _unitOfWorkLog;
        public FundingProviderLogFactory(IUtilities utilities , IUnitOfWorkLog unitOfWorkLog)
        {
            _utilities = utilities;
            _unitOfWorkLog = unitOfWorkLog;
        }
        public Core.Entities.Logs.Providers.Integration InitServiceLog(Provider provicer)
        {
            Core.Entities.Logs.Providers.Integration logEntity = CreateServiceRequestLog(provicer.Key);
            logEntity.UserIp = _utilities.GetUserIp();
            logEntity.ServerIp = _utilities.GetServerIp();
            logEntity.UserAgent = _utilities.GetUserAgent();
            logEntity.CreateDate = DateTime.Now;
            return logEntity;
        }
        public void SaveServiceLog(Core.Entities.Logs.Providers.Integration log)
        {
            if(log is AlrajhiIntegration)
            {
                _unitOfWorkLog.AlrajhiIntegration.AddAsync(log as AlrajhiIntegration);
            }
            if (log is AlarabiIntegration)
            {
                _unitOfWorkLog.AlarabiIntegration.AddAsync(log as AlarabiIntegration);
            }
            if (log is AlahliIntegration)
            {
                _unitOfWorkLog.AlahliIntegration.AddAsync(log as AlahliIntegration);
            }
            _unitOfWorkLog.CompleteAsync();
        }
        public Core.Entities.Logs.Providers.Integration CreateServiceRequestLog(string key)
        {
            switch (key.ToLower())
            {
                case "alrajhi":
                    return new AlrajhiIntegration();

                case "alahli":
                    return new AlahliIntegration();

                case "alarabi":
                    return new AlarabiIntegration();
                default:
                    return null;
            }
        }


    }
}

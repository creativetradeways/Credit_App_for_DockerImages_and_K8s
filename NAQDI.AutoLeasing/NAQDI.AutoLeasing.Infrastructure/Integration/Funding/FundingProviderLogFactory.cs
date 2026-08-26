using System;
using NAQDI.AutoLeasing.Core.Entities.Logs.Providers;
using NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Providers;
using NAQDI.AutoLeasing.Core.Helpers;
using NAQDI.AutoLeasing.Core.Inegration.Funding;
using NAQDI.AutoLeasing.Core.UnitOfWork;

namespace NAQDI.AutoLeasing.Infrastructure.Integration.Funding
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
        public Core.Entities.Logs.Providers.Integration InitServiceLog(Core.Entities.AutoLeasing.Providers.Provider provicer)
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

            if (log is SbnIntegration)
            {
                _unitOfWorkLog.SbnIntegration.AddAsync(log as SbnIntegration);
            }
            if (log is SabIntegration)
            {
                _unitOfWorkLog.SabIntegration.AddAsync(log as SabIntegration);
            }
            if (log is AlinmaIntegration)
            {
                _unitOfWorkLog.AlinmaIntegration.AddAsync(log as AlinmaIntegration);
            }
            if (log is AlbiladIntegration)
            {
                _unitOfWorkLog.AlbiladIntegration.AddAsync(log as AlbiladIntegration);
            }
            if (log is AljaziraIntegration)
            {
                _unitOfWorkLog.AljaziraIntegration.AddAsync(log as AljaziraIntegration);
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
                case "sbn":
                    return new SbnIntegration();
                case "sab":
                    return new SabIntegration();
                case "aljazira":
                    return new AljaziraIntegration();
                case "alinma":
                    return new AlinmaIntegration();
                case "albilad":
                    return new AlbiladIntegration();
                default:
                    return null;
            }
        }

       
    }
}

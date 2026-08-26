using System;
using System.Threading;
using MediatR;
using CREDIT.AutoLeasing.Core.Entities.Logs.Providers;
using CREDIT.Core.Entities.Logs.Providers;
using CREDIT.Core.Entities.Providers;
using CREDIT.Core.Helpers;
using CREDIT.Core.Inegration.Funding;
using CREDIT.Core.UnitOfWork;
using CREDIT.Infrastructure.Service.Log;

namespace CREDIT.Integeration.Application.Providers.Funding
{
    public class FundingProviderLogFactory : IFundingProviderLogFactory
    {
        private readonly IUtilities _utilities;
        public readonly IMediator _mediator;
        public FundingProviderLogFactory(IUtilities utilities, IMediator mediator)
        {
            _utilities = utilities;
            this._mediator = mediator;
        }
        public Core.Entities.Logs.Providers.IntegrationBase InitServiceLog(Provider provider)
        {
            Core.Entities.Logs.Providers.IntegrationBase logEntity = CreateServiceRequestLog(provider.Key);
            logEntity.UserIp = _utilities.GetUserIp();
            logEntity.ServerIp = _utilities.GetServerIp();
            logEntity.UserAgent = _utilities.GetUserAgent();
            logEntity.CreateDate = DateTime.Now;
            return logEntity;
        }
        public void SaveServiceLog(Core.Entities.Logs.Providers.IntegrationBase log, CancellationToken token)
        {
            //_mediator.Publish(new NqdiLogEvent
            //{
            //    Log = log 
            //}, token); 
        }
        public Core.Entities.Logs.Providers.IntegrationBase CreateServiceRequestLog(string key)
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

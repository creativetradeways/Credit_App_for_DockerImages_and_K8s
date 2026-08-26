using NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Providers;
using NAQDI.AutoLeasing.Core.Helpers;
using NAQDI.AutoLeasing.Core.Inegration.Funding;
using NAQDI.AutoLeasing.Core.UnitOfWork;
using NAQDI.AutoLeasing.Infrastructure.Integration.Funding.Providers;

namespace NAQDI.AutoLeasing.Infrastructure.Integration.Funding
{
    public class FundingProviderFactory : IFundingProviderFactory
    {

        private IUtilities Utilities { set; get; }
        private IFundingProviderLogFactory ProviderLogFactory { set; get; }
        private IHttpClient HttpClient { set; get; }
        private IUnitOfWorkLog UnitOfWorkLog { set; get; }
        public FundingProviderFactory(
            IUtilities utilities,
            IFundingProviderLogFactory providerLogFactory,
            IHttpClient httpClient,
            IUnitOfWorkLog unitOfWorkLog)
        {
            this.Utilities = utilities;
            this.ProviderLogFactory = providerLogFactory;
            this.HttpClient = httpClient;
            this.UnitOfWorkLog = unitOfWorkLog;
        }
        public IFundingProvider Create(Provider provider)
        {
            switch (provider.Key.ToLower())
            {
                case "alrajhi":
                    return new AlrajhiProvider(provider, Utilities, ProviderLogFactory, HttpClient, UnitOfWorkLog);
                case "alahli":
                    return new AlahliProvider(provider, Utilities, ProviderLogFactory, HttpClient, UnitOfWorkLog);
                case "alarabi":
                    return new AlarabiProvider(provider, Utilities, ProviderLogFactory, HttpClient, UnitOfWorkLog);
                case "sbn":
                    return new SbnProvider(provider, Utilities, ProviderLogFactory, HttpClient, UnitOfWorkLog);
                case "sab":
                    return new SabProvider(provider, Utilities, ProviderLogFactory, HttpClient, UnitOfWorkLog);
                case "aljazira":
                    return new AljaziraProvider(provider, Utilities, ProviderLogFactory, HttpClient, UnitOfWorkLog);
                case "alinma":
                    return new AlinmaProvider(provider, Utilities, ProviderLogFactory, HttpClient, UnitOfWorkLog);
                case "albilad":
                    return new AlbiladProvider(provider, Utilities, ProviderLogFactory, HttpClient, UnitOfWorkLog);
                default:
                    return null;
            }
        }
    }
}

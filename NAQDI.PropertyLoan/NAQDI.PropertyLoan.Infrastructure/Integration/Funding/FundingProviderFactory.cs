using NAQDI.PropertyLoan.Core.Entities.PropertyLoan.Providers;
using NAQDI.PropertyLoan.Core.Helpers;
using NAQDI.PropertyLoan.Core.Inegration.Funding;
using NAQDI.PropertyLoan.Core.UnitOfWork;
using NAQDI.PropertyLoan.Infrastructure.Integration.Funding.Providers;

namespace NAQDI.PropertyLoan.Infrastructure.Integration.Funding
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
            this.HttpClient= httpClient;
            this.UnitOfWorkLog = unitOfWorkLog;
        }
        public IFundingProvider Create(Provider provider)
        {
            switch (provider.Key.ToLower())
            {
                case "alrajhi":
                    return new AlrajhiProvider(provider,Utilities , ProviderLogFactory,HttpClient ,UnitOfWorkLog);

                case "alahli":
                    return new AlahliProvider(provider, Utilities, ProviderLogFactory, HttpClient, UnitOfWorkLog);

                case "alarabi":
                    return new AlarabiProvider(provider, Utilities, ProviderLogFactory, HttpClient, UnitOfWorkLog);

                default:
                    return null;
            }
        }
    }
}

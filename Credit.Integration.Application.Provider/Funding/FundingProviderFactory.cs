using CREDIT.Core.Entities.Providers;
using CREDIT.Core.Helpers;
using CREDIT.Core.Inegration.Funding;
using CREDIT.Core.UnitOfWork;
using CREDIT.Integeration.Application.Providers.Funding.Providers;
using CREDIT.Integeration.Application.Providers.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;


namespace CREDIT.Integeration.Application.Providers.Funding
{
    public class FundingProviderFactory : IFundingProviderFactory
    {
        private readonly IServiceProvider _serviceProvider;
        private IUtilities Utilities { set; get; }
        private IFundingProviderLogFactory ProviderLogFactory { set; get; }
        private IHttpClient HttpClient { set; get; }
        //public FundingProviderFactory(
        //    IUtilities utilities,
        //    IFundingProviderLogFactory providerLogFactory,
        //    IHttpClient httpClient
        //    )
        //{
        //    this.Utilities = utilities;
        //    this.ProviderLogFactory = providerLogFactory;
        //    this.HttpClient= httpClient;

        //}

        public FundingProviderFactory(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public IFundingProvider Create(Provider provider)
        {
            switch (provider.Key.ToLower())
            {
                //case "alrajhi":
                //    return new AlrajhiProvider(provider, Utilities, ProviderLogFactory, HttpClient);
                //case "alahli":
                //    return new AlahliProvider(provider, Utilities, ProviderLogFactory, HttpClient);
                //case "alarabi":
                //    return new AlarabiProvider(provider, Utilities, ProviderLogFactory, HttpClient);
                //case "sbn":
                //    return new SbnProvider(provider, Utilities, ProviderLogFactory, HttpClient);
                //case "sab":
                //    return new SabProvider(provider, Utilities, ProviderLogFactory, HttpClient);
                //case "aljazira":
                //    return new AljaziraProvider(provider, Utilities, ProviderLogFactory, HttpClient);
                //case "alinma":
                //    return new AlinmaProvider(provider, Utilities, ProviderLogFactory, HttpClient);
                //case "albilad":
                //    return new AlbiladProvider(provider, Utilities, ProviderLogFactory, HttpClient);
                //default:
                //    return null;
                case "alrajhi":
                    return ActivatorUtilities.CreateInstance<AlrajhiProvider>(_serviceProvider, provider);
                case "alahli":
                    return ActivatorUtilities.CreateInstance<AlahliProvider>(_serviceProvider, provider);
                case "alarabi":
                    return ActivatorUtilities.CreateInstance<AlarabiProvider>(_serviceProvider, provider);
                case "sbn":
                    return ActivatorUtilities.CreateInstance<SbnProvider>(_serviceProvider, provider);
                case "sab":
                    return ActivatorUtilities.CreateInstance<SabProvider>(_serviceProvider, provider);
                case "aljazira":
                    return ActivatorUtilities.CreateInstance<AljaziraProvider>(_serviceProvider, provider);
                case "alinma":
                    return ActivatorUtilities.CreateInstance<AlinmaProvider>(_serviceProvider, provider);
                case "albilad":
                    return ActivatorUtilities.CreateInstance<AlbiladProvider>(_serviceProvider, provider);
                case "riyadbank":
                    return ActivatorUtilities.CreateInstance<RiyadBankProvider>(_serviceProvider, provider);
                default:
                    return null;
            }
        }
    }
}

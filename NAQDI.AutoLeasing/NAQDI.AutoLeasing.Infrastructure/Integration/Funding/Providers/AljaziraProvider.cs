using NAQDI.AutoLeasing.Core.Dto.Integraion.Funding;
using NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Providers;
using NAQDI.AutoLeasing.Core.Helpers;
using NAQDI.AutoLeasing.Core.Inegration.Funding;
using NAQDI.AutoLeasing.Core.UnitOfWork;

namespace NAQDI.AutoLeasing.Infrastructure.Integration.Funding.Providers
{
    public class AljaziraProvider : RestfulInsuranceProvider
    {
        public AljaziraProvider(Provider provider,
            IUtilities utilities,
            IFundingProviderLogFactory providerLogFactory,
            IHttpClient httpClient,
            IUnitOfWorkLog unitOfWorkLog) : base(provider, utilities, providerLogFactory, httpClient, unitOfWorkLog) { }

        protected override FundingResponseDto GetfundingResponseObject(FundingResponseDto response)
        {
            return base.GetfundingResponseObject(response);
        }
        protected override FundingRequestDto HandleGetFundingRequest(FundingRequestDto request)
        {
            return base.HandleGetFundingRequest(request);
        }

    }
}

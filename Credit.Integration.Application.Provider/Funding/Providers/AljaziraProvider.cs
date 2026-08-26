using CREDIT.Core.Dto.Integraion.Funding;
using CREDIT.Core.Entities.Providers;
using CREDIT.Core.Helpers;
using CREDIT.Core.Inegration.Funding;
using CREDIT.Core.UnitOfWork;

namespace CREDIT.Integeration.Application.Providers.Funding.Providers
{
    public class AljaziraProvider : RestfulInsuranceProvider
    {
        public AljaziraProvider(Provider provider,
            IUtilities utilities,
            IFundingProviderLogFactory providerLogFactory,
            IHttpClient httpClient ) : base(provider, utilities, providerLogFactory, httpClient ) { }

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

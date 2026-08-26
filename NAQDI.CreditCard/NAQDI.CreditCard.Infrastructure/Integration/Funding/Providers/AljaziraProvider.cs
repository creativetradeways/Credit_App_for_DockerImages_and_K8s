using NAQDI.CreditCard.Core.Dto.Integraion.Funding;
using NAQDI.CreditCard.Core.Entities.CreditCard.Providers;
using NAQDI.CreditCard.Core.Helpers;
using NAQDI.CreditCard.Core.Inegration.Funding;
using NAQDI.CreditCard.Core.UnitOfWork;

namespace NAQDI.CreditCard.Infrastructure.Integration.Funding.Providers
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

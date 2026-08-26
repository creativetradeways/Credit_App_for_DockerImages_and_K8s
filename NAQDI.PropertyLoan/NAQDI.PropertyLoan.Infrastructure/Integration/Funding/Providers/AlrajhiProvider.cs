using NAQDI.PropertyLoan.Core.Dto.Integraion.Funding;
using NAQDI.PropertyLoan.Core.Entities.PropertyLoan.Providers;
using NAQDI.PropertyLoan.Core.Helpers;
using NAQDI.PropertyLoan.Core.Inegration.Funding;
using NAQDI.PropertyLoan.Core.UnitOfWork;

namespace NAQDI.PropertyLoan.Infrastructure.Integration.Funding.Providers
{
    public class AlrajhiProvider : RestfulInsuranceProvider
    {
        public AlrajhiProvider(Provider provider,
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

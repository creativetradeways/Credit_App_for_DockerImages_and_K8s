using NAQDI.Core.Entities.PropertyLoan.Providers;

namespace NAQDI.Core.Inegration.Funding
{
    public interface IFundingProviderFactory
    {
        IFundingProvider Create(Provider provider);
    }
}

using CREDIT.Core.Entities. Providers;

namespace CREDIT.Core.Inegration.Funding
{
    public interface IFundingProviderFactory
    {
        IFundingProvider Create(Provider provider);
    }
}

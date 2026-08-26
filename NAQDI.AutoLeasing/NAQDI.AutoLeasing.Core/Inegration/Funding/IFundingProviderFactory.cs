using NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Providers;

namespace NAQDI.AutoLeasing.Core.Inegration.Funding
{
    public interface IFundingProviderFactory
    {
        IFundingProvider Create(Provider provider);
    }
}

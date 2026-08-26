using NAQDI.AutoLeasing.Core.Entities.Logs.Providers;
using NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Providers;

namespace NAQDI.AutoLeasing.Core.Inegration.Funding
{
    public interface IFundingProviderLogFactory
    {
        Integration InitServiceLog(Provider provicer);
        void SaveServiceLog(Integration log);
    }
}

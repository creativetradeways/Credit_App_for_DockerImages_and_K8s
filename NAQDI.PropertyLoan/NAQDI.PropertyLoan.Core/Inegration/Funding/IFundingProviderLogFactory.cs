using NAQDI.Core.Entities.Logs.Providers;
using NAQDI.Core.Entities.PropertyLoan.Providers;

namespace NAQDI.Core.Inegration.Funding
{
    public interface IFundingProviderLogFactory
    {
        Integration InitServiceLog(Provider provicer);
        void SaveServiceLog(Integration log);
    }
}

using CREDIT.Core.Entities.Logs.Providers;
using CREDIT.Core.Entities. Providers;
using System.Threading;

namespace CREDIT.Core.Inegration.Funding
{
    public interface IFundingProviderLogFactory
    {
        CREDIT.Core.Entities.Logs.Providers.IntegrationBase InitServiceLog(Provider provicer);
        void SaveServiceLog(CREDIT.Core.Entities.Logs.Providers.IntegrationBase log, CancellationToken token);
    }
}

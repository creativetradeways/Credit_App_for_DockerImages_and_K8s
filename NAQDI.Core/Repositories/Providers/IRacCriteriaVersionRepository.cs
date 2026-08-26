using CREDIT.Core.Entities.Providers;
using CREDIT.Core.Repositories.Base;
using System.Threading.Tasks;
using System.Threading;
using System.Collections.Generic;

namespace CREDIT.Core.Repositories.Providers
{
    public interface IRacCriteriaVersionRepository : IRepository<RacCriteriaVersion>
    {
        Task<List<RacCriteriaVersion>> GetVersionsByRacCriteriaIdAsync(
            long racCriteriaId,
            CancellationToken token);
        Task<RacCriteriaVersion> GetVersionByNumberAsync(
            long racCriteriaId,
            int versionNumber,
            CancellationToken token);
    }
}

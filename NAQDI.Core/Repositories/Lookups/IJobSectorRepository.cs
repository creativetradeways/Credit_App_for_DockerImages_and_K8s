using CREDIT.Core.Entities.Lookups;
using CREDIT.Core.Repositories.Base;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Threading;

namespace CREDIT.Core.Repositories.Lookups
{
    public interface IJobSectorRepository : IRepository<JobSector>
    {
		Task<List<JobSector>> GetByIdsAsync(List<int> ids, CancellationToken token);

	}
}

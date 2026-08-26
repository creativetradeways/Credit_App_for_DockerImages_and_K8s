using CREDIT.Core.Entities.Lookups;
using CREDIT.Core.Repositories.Base;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Threading;

namespace CREDIT.Core.Repositories.Lookups
{
    public interface IMilitaryJobTitleRepository : IRepository<MilitaryJobTitle>
    {
		Task<List<MilitaryJobTitle>> GetByIdsAsync(List<int> ids, CancellationToken token);

	}
}

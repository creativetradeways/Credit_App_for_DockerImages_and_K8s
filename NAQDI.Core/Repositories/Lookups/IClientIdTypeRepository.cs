using CREDIT.Core.Entities.Lookups;
using CREDIT.Core.Repositories.Base;
using System.Threading.Tasks;
using System.Threading;

namespace CREDIT.Core.Repositories.Lookups
{
	public interface IClientIdTypeRepository : IRepository<ClientIdType>
	{
		Task<bool> GetClientByIdAsync(int id, CancellationToken token);

	}
}

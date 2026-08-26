using CREDIT.Core;
using CREDIT.Core.Entities.Lookups;
using CREDIT.Core.Global;
using CREDIT.Core.Repositories.Lookups;
using CREDIT.Infrastructure.Data;
using CREDIT.Infrastructure.Repositories.Base;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Infrastructure.Repositories.Lookups
{
	public class ClientIdTypeRepository : Repository<ClientIdType>, IClientIdTypeRepository
	{
		private readonly DbSet<ClientIdType> _dbSet;
		private readonly GlobalInfo _globalInfo;
		private readonly AppSettingsConfiguration _settings;

		public ClientIdTypeRepository(NaqdiContext context, GlobalInfo globalInfo,
			AppSettingsConfiguration settings) : base(context)
		{
			_dbSet = Context.Set<ClientIdType>();
			_globalInfo = globalInfo;
			_settings = settings;
		}
		public async Task<bool> GetClientByIdAsync(int id, CancellationToken token)
		{
			return await _dbSet
				   .Where(entity => entity.Id == id)
				   .AnyAsync(token);
		}
	}
}

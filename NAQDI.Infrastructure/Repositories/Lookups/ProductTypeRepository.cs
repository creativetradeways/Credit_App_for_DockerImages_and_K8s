
using CREDIT.Core.Entities.Lookups;
using CREDIT.Core.Repositories.Lookups;
using CREDIT.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Threading;
using CREDIT.Infrastructure.Repositories.Base;
using CREDIT.Core.Global;
using CREDIT.Core;
using System.Linq;

namespace CREDIT.Infrastructure.Repositories.Lookups
{
    public class ProductTypeRepository : Repository<ProductType>, IProductTypeRepository
    {
        private readonly DbSet<ProductType> _dbSet;
        private readonly GlobalInfo _globalInfo;
        private readonly AppSettingsConfiguration _settings;

        public ProductTypeRepository(NaqdiContext context, GlobalInfo globalInfo,
            AppSettingsConfiguration settings) : base(context)
        {
            _dbSet = Context.Set<ProductType>();
            _globalInfo = globalInfo;
            _settings = settings;
        }
        public async Task<bool> GetProductByIdAsync(int id, CancellationToken token)
        {
            return await _dbSet
                   .Where(entity => entity.Id == id)  
                   .AnyAsync(token);
        }
    }
}

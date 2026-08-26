using Microsoft.EntityFrameworkCore;
using CREDIT.Core;
using CREDIT.Core.Entities.CREDIT.Vehicle;
using CREDIT.Core.Entities.Providers;
using CREDIT.Core.Global;
using CREDIT.Infrastructure.Data;
using CREDIT.Infrastructure.Repositories.Base;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq.Dynamic.Core;
using System.Linq;
using CREDIT.Core.Dto.NQDI.Provider;
using System;
using CREDIT.Core.Repositories.Providers;

namespace CREDIT.Infrastructure.Repositories.Providers
{

    public class ProviderRepository : Repository<Provider>, IProviderRepository
    {
        private readonly DbSet<Provider> _dbSet;
        private readonly GlobalInfo _globalInfo;
        private readonly AppSettingsConfiguration _settings;

        public ProviderRepository(NaqdiContext econtext, GlobalInfo globalInfo,
            AppSettingsConfiguration settings) : base(econtext)
        {
            _dbSet = Context.Set<Provider>();
            _globalInfo = globalInfo;
            _settings = settings;
        }

        public async Task<Provider> GetById(long id, CancellationToken token)
        {
            return await _dbSet.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id , token);

        }
        public async Task<List<Provider>> GetProvidersByType(int providerTypeId, CancellationToken token)
        {
            return await _dbSet.Where(x => x.ProviderTypeId == providerTypeId && x.IsActive && x.IsDeleted == false).ToListAsync(token);
        }

        public async Task<ICollection<Provider>> GetAll()
        {
            var userTickets = await _dbSet.ToListAsync();
            return userTickets;
        }
        public async Task<ICollection<Provider>> GetAllAsync(ProviderPagingInputDto pagingInputDto, bool? isExport = null)
        {
            var query = _dbSet.AsQueryable();
            if (pagingInputDto.HiddenFilter != null)
            {
                query = query.Where(pagingInputDto.HiddenFilter);
            }
            if (pagingInputDto.Filter != null)
            {
                var props = typeof(Provider).GetProperties()
                    .Where(prop => Attribute.IsDefined(prop, typeof(Attribute)));
                var condition = "";
                foreach (var p in props)
                {
                    condition = (condition == "" ? condition : condition + " || ") + p.Name + ".Contains(@0)";
                }
                query = query.Where(condition, pagingInputDto.Filter);
            }
            if (pagingInputDto.FromDate != null)
            {
                query = query.Where(u => u.CreateDate >= pagingInputDto.FromDate);
            }
            if (pagingInputDto.ToDate != null)
            {
                query = query.Where(u => u.CreateDate <= pagingInputDto.ToDate);
            }
            if (pagingInputDto.ProviderName != null)
            {
                query = query.Where(u => u.NameEn.ToLower().Contains(pagingInputDto.ProviderName.ToLower()) || u.NameAr.Contains(pagingInputDto.ProviderName));
            }
            if (pagingInputDto.Email != null)
            {
                query = query.Where(u => u.Email.Contains(pagingInputDto.Email));
            }
            if (pagingInputDto.PhoneNumber != null)
            {
                query = query.Where(u => u.PhoneNumber.Contains(pagingInputDto.PhoneNumber));
            }
            if (pagingInputDto.isActive != null)
            {
                query = query.Where(u => pagingInputDto.isActive == "1" ? u.IsActive : !u.IsActive);
            }
            var total = await query.CountAsync();
            var order = query.OrderBy(pagingInputDto.OrderByField + " " + pagingInputDto.OrderType);
            return await order.ToListAsync();
        }
    }
}

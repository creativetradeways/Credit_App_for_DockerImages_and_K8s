using CREDIT.Core;
using CREDIT.Core.Dto.NQDI.Provider;
using CREDIT.Core.Entities.Funding;
using CREDIT.Core.Entities.Providers;
using CREDIT.Core.Global;
using CREDIT.Core.Repositories.Providers;
using CREDIT.Infrastructure.Data;
using CREDIT.Infrastructure.Repositories.Base;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Infrastructure.Repositories.Providers
{

    public class ProviderCommissionRepository : Repository<ProviderCommission>, IProviderCommissionRepository
    {
        private readonly DbSet<ProviderCommission> _dbSet;
        private readonly GlobalInfo _globalInfo;
        private readonly AppSettingsConfiguration _settings;

        public ProviderCommissionRepository(NaqdiContext econtext, GlobalInfo globalInfo,
            AppSettingsConfiguration settings) : base(econtext)
        {
            _dbSet = Context.Set<ProviderCommission>();
            _globalInfo = globalInfo;
            _settings = settings;
        }

        public async Task<List<ProviderCommission>> GetByProviderId(long id, CancellationToken token)
        {
            return await _dbSet
       .AsNoTracking()
       .Where(x => x.ProviderId == id)
       .ToListAsync(token);

        }


        public async Task<ProviderCommission> GetByAmountRangeandProductTypeId(FundingResponse userFunding, CancellationToken token)
        {
            return
            await _dbSet
         .AsNoTracking()
         .Where(x => userFunding.TotalAmountFinancing >= x.AmountFrom && userFunding.TotalAmountFinancing <= x.AmountTo && x.ProductId==userFunding.ProductTypeId)
         .FirstOrDefaultAsync(token);

        }


        public async Task<ProviderCommission> GetById(long id, CancellationToken token)
        {
            return await _dbSet
       .Where(x => x.Id == id)
       .FirstOrDefaultAsync(token);

        }
        public async Task<ICollection<ProviderCommission>> GetAll()
        {
            var userTickets = await _dbSet.ToListAsync();
            return userTickets;
        }
        public async Task<ICollection<ProviderCommission>> GetAllAsync(ProviderCommissionPagingInputDto pagingInputDto, bool? isExport = null)
        {
            var query = _dbSet.AsQueryable();
            if (pagingInputDto.HiddenFilter != null)
            {
                query = query.Where(pagingInputDto.HiddenFilter);
            }
            if (pagingInputDto.Filter != null)
            {
                var props = typeof(ProviderCommission).GetProperties()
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
            if (pagingInputDto.ProviderId > 0)
            {
                query = query.Where(u => u.ProviderId == pagingInputDto.ProviderId);
            }
            var total = await query.CountAsync();
            var order = query.OrderBy(pagingInputDto.OrderByField + " " + pagingInputDto.OrderType);
            return await order.ToListAsync();
        }
    }
}
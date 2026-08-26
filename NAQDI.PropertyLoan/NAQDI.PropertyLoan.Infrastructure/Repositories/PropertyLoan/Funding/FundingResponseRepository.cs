using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using NAQDI.PropertyLoan.Core.Global;
using NAQDI.PropertyLoan.Infrastructure.Data;
using NAQDI.PropertyLoan.Infrastructure.Repositories.Base;
using System.Linq.Dynamic.Core;
using System.Linq;
using System.Collections.Generic;
using System;
using NAQDI.PropertyLoan.Core.Entities.PropertyLoan.Funding;
using NAQDI.PropertyLoan.Core.Repositories.PropertyLoan.Funding;

namespace NAQDI.PropertyLoan.Infrastructure.Repositories.PropertyLoan.Funding
{
    public class FundingResponseRepository : Repository<FundingResponse>, IFundingResponseRepository
    {
        private readonly DbSet<FundingResponse> _dbSet;
        private readonly GlobalInfo _globalInfo;

        public FundingResponseRepository(NaqdiPropertyLoanContext econtext, GlobalInfo globalInfo) : base(econtext)
        {
            _dbSet = Context.Set<FundingResponse>();
            this._globalInfo = globalInfo;
        }

        public async Task<List<FundingResponse>> GetAllFundingByUserIdAsync(string userId)
        {
            return await Context.FundingResponse.Where(p => p.CreateUser == userId && p.QuotationExpiryDate > DateTime.Now).ToListAsync();

        }

        public async Task<FundingResponse> GetFunding(string refId)
        {
            return await Context.FundingResponse.SingleOrDefaultAsync(p => p.ReferenceId == refId);
        }
        public async Task<FundingResponse> GetFunding(string refId, string externalId)
        {
            return await Context.FundingResponse.SingleOrDefaultAsync(p => p.ReferenceId == refId && p.ExternalId == externalId);
        }

        public async Task<FundingResponse> UpdateFundingResponse(FundingResponse response)
        {
            return Context.FundingResponse.Update(response).Entity;
        }
    }
}

using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using NAQDI.CreditCard.Core.Global;
using NAQDI.CreditCard.Infrastructure.Data;
using NAQDI.CreditCard.Infrastructure.Repositories.Base;
using System.Linq.Dynamic.Core;
using System.Linq;
using System.Collections.Generic;
using System;
using NAQDI.CreditCard.Core.Entities.CreditCard.Funding;
using NAQDI.CreditCard.Core.Repositories.CreditCard.Funding;

namespace NAQDI.CreditCard.Infrastructure.Repositories.CreditCard.Funding
{
    public class FundingResponseRepository : Repository<FundingResponse>, IFundingResponseRepository
    {
        private readonly DbSet<FundingResponse> _dbSet;
        private readonly GlobalInfo _globalInfo;

        public FundingResponseRepository(NaqdiCreditCardContext econtext, GlobalInfo globalInfo) : base(econtext)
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
            return await Context.FundingResponse.Include(x => x.CreditCardFees).SingleOrDefaultAsync(p => p.ReferenceId == refId && p.ExternalId == externalId);
        }

        public async Task<FundingResponse> UpdateFundingResponse(FundingResponse response)
        {
            return Context.FundingResponse.Update(response).Entity;
        }

        public async Task<List<FundingResponse>> GetUserLastFundingByExternalId(string externalId)
        {
            return await Context.FundingResponse.Where(p => p.ExternalId == externalId)
                .Include(x => x.CreditCardFees).ThenInclude(x => x.FeesType).Include(x=> x.Provider).OrderBy(x => x.CreateDate).ToListAsync();
        }
        public async Task<List<FundingResponse>> GetLastActiveQuotationsByInquiryId(long inquiryId)
		{
			return await Context.FundingResponse.Where(p => p.FundingRequest.InquiryId == inquiryId).OrderBy(x => x.CreateDate).ToListAsync();
		}

        public async Task<FundingResponse> GetUserLastFundingByExternalIdAndReferenceId(string externalId, string refenceId)
        {
            return await Context.FundingResponse.Where(p => p.ExternalId == externalId && p.ReferenceId == refenceId)
     .Include(x => x.CreditCardFees).ThenInclude(x => x.FeesType).Include(x => x.Provider).OrderBy(x => x.CreateDate).FirstOrDefaultAsync();
        }
    }
}

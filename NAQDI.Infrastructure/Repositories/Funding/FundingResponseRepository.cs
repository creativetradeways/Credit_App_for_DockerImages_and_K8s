using CREDIT.Core.Entities.Funding;
using CREDIT.Core.Entities.Users;
using CREDIT.Core.Global;
using CREDIT.Core.Repositories.Funding;
using CREDIT.Infrastructure.Data;
using CREDIT.Infrastructure.Repositories.Base;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Infrastructure.Repositories.Funding
{
    public class FundingResponseRepository : Repository<FundingResponse>, IFundingResponseRepository
    {
        private readonly DbSet<FundingResponse> _dbSet;
        private readonly GlobalInfo _globalInfo;

        public FundingResponseRepository(NaqdiContext econtext, GlobalInfo globalInfo) : base(econtext)
        {
            _dbSet = Context.Set<FundingResponse>();
            this._globalInfo = globalInfo;
        }

        public async Task<List<FundingResponse>> GetAllFundingsByUserIdAndTypeAsync(string userId, bool isInitital, CancellationToken token)
        {
            return await Context.FundingResponse.
                Where(p => p.CreateUser == userId && p.IsInititalFunding == isInitital).
                OrderByDescending(x=> x.CreateDate).ToListAsync(token);
        }

        public async Task<List<FundingResponse>> GetAllFundingByUserIdAsync(string userId, int productTypeId, CancellationToken token)
        {
            return await Context.FundingResponse.Where(p => p.CreateUser == userId && p.QuotationExpiryDate > DateTime.Now && p.ProductTypeId == productTypeId).ToListAsync(token);

        }

        public async Task<List<FundingResponse>> GetAllFundingByUserIdAndReference(string userId , List<string> refId, int ProductTypeId , CancellationToken token)
        {
            return await Context.FundingResponse.Where(p => p.CreateUser == userId && p.ProductTypeId == ProductTypeId && refId.Any(item => item.Equals(p.ReferenceId))
            ).ToListAsync(token);

        }

        public async Task<FundingResponse> GetFunding(string refId, int ProductTypeId , CancellationToken token)
        {
            return await Context.FundingResponse.Include(x=> x.Provider).SingleOrDefaultAsync(p => p.ReferenceId == refId && p.ProductTypeId == ProductTypeId , token);
        }
        public async Task<FundingResponse> GetFunding(string refId, string externalId, int ProductTypeId , CancellationToken token)
        {
            return await Context.FundingResponse.SingleOrDefaultAsync(p => p.ReferenceId == refId && p.ExternalId == externalId && p.ProductTypeId == ProductTypeId , token);
        }

        public async Task<List<FundingResponse>> GetUserLastFundingByExternalId(string externalId, int ProductTypeId , CancellationToken token)
        {
            return await Context.FundingResponse.Include(x => x.Provider).Include(x=> x.FundingRequest)
                                                .Where(p => p.ExternalId == externalId && p.ProductTypeId == ProductTypeId).OrderBy(x => x.CreateDate).ToListAsync(token);
        }
        public async Task<FundingResponse> GetUserLastFundingByExternalIdAndReferenceId(string externalId, string  referenceId, int ProductTypeId , CancellationToken token)
        {
            return await Context.FundingResponse.Include(x => x.Provider)
                                                .Where(p => p.ExternalId == externalId && p.ReferenceId ==referenceId && p.ProductTypeId == ProductTypeId).OrderBy(x => x.CreateDate).FirstOrDefaultAsync(token);
        }

        public async Task<FundingResponse> UpdateFundingResponse(FundingResponse response, CancellationToken token)
        {
            return Context.FundingResponse.Update(response).Entity;
        }
		public async Task<List<FundingResponse>> GetLastActiveQuotationsByInquiryId(long inquiryId, CancellationToken token)
		{
			return await Context.FundingResponse.Where(p => p.FundingRequest.InquiryId == inquiryId).OrderBy(x => x.CreateDate).ToListAsync(token);
		}
		public async Task<List<FundingResponse>> GetListOfOfferRejected(string userID, CancellationToken token)
		{
			return await Context.FundingResponse.Where(p => p.CreateUser== userID && p.IsOfferAccepted==false).ToListAsync(token);
		}
		public async Task<List<FundingResponse>> GetListPaymentUnUsed(string userID, CancellationToken token)
		{
			return await Context.FundingResponse.Where(p => p.CreateUser== userID && p.IsPaymentUsed==false).ToListAsync(token);
		}


        public async Task<int> UpdateFundingResponsePaymentStatus(string referenceId, string userId, bool isPaymentUsed, CancellationToken token)
        {

            // Find the matching record
            //var responseItem = await Context.FundingResponse.SingleOrDefaultAsync(q => q.ReferenceId == referenceId && q.CreateUser== userId, token);
            var responseItem =  await Context.FundingResponse.Where(p => p.CreateUser == userId && p.IsPaymentUsed == isPaymentUsed).ToListAsync(token);

            if (responseItem.Count == 0)
                return 0; 
            foreach (var item in responseItem)
            {
                item.IsPaymentUsed = isPaymentUsed;
            }
          
            return await Context.SaveChangesAsync(token);

        }


        public async Task<int> UpdateFundingResponseStatus(string referenceId,bool IsOfferAccepted,string rejectionReason, CancellationToken token)
        {

            // Find the matching record
            var responseItem = await Context.FundingResponse
                .SingleOrDefaultAsync(q => q.ReferenceId == referenceId, token);

            if (responseItem == null)
                return 0; // Nothing to update

            // Update the property
            responseItem.IsOfferAccepted = IsOfferAccepted;
            responseItem.RejectionReason = rejectionReason; 

            // Save changes to database
            return await Context.SaveChangesAsync(token);

        }

    }
}

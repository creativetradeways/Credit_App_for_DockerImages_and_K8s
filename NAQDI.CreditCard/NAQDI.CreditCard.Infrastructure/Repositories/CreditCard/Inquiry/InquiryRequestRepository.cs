using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using NAQDI.CreditCard.Core.Global;
using NAQDI.CreditCard.Infrastructure.Data;
using NAQDI.CreditCard.Infrastructure.Repositories.Base;
using System.Linq.Dynamic.Core;
using System.Linq;
using NAQDI.CreditCard.Core.Entities.CreditCard.Inquiry;
using NAQDI.CreditCard.Core.Repositories.CreditCard.Inquiry;

namespace NAQDI.CreditCard.Infrastructure.Repositories.CreditCard.Inquiry
{
    public class InquiryRequestRepository : Repository<InquiryRequest>, IInquiryRequestRepository
    {
        private readonly DbSet<InquiryRequest> _dbSet;
        private readonly GlobalInfo _globalInfo;

        public InquiryRequestRepository(NaqdiCreditCardContext econtext, GlobalInfo globalInfo) : base(econtext)
        {
            _dbSet = Context.Set<InquiryRequest>();
            this._globalInfo = globalInfo;
        }

        public async Task<InquiryRequest> GetFirstOrDefault(string external, string clientId)
        {
            return await Context.InquiryRequest.Where(p => p.ClientId == clientId && p.ExternalId == external).FirstOrDefaultAsync();
        }
        public async Task<InquiryRequest> GetFirstOrDefault(string external)
        {
            return await Context.InquiryRequest.Where(p => p.ExternalId == external).FirstOrDefaultAsync();
        }
        public async Task<InquiryRequest> GetInquiryRequestByProductID(int productId , string clientId)
        {
            return await Context.InquiryRequest.Where(p => p.ClientId == clientId && p.ProductTypeId == productId)
                .OrderByDescending(x=>x.CreateDate).FirstOrDefaultAsync();
        }

        public async Task<InquiryRequest> GetLastInquiryForClient(string clientId)
        {
            return await Context.InquiryRequest.Where(p => p.ClientId == clientId)
                .OrderByDescending(x => x.CreateDate)
                .FirstOrDefaultAsync();
        }
    }


}

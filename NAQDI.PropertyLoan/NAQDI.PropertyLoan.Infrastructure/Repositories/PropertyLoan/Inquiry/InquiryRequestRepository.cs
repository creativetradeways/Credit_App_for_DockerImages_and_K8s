using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using NAQDI.PropertyLoan.Core.Global;
using NAQDI.PropertyLoan.Infrastructure.Data;
using NAQDI.PropertyLoan.Infrastructure.Repositories.Base;
using System.Linq.Dynamic.Core;
using System.Linq;
using NAQDI.PropertyLoan.Core.Entities.PropertyLoan.Inquiry;
using NAQDI.PropertyLoan.Core.Repositories.PropertyLoan.Inquiry;

namespace NAQDI.PropertyLoan.Infrastructure.Repositories.PropertyLoan.Inquiry
{
    public class InquiryRequestRepository : Repository<InquiryRequest>, IInquiryRequestRepository
    {
        private readonly DbSet<InquiryRequest> _dbSet;
        private readonly GlobalInfo _globalInfo;

        public InquiryRequestRepository(NaqdiPropertyLoanContext econtext, GlobalInfo globalInfo) : base(econtext)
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
    }


}

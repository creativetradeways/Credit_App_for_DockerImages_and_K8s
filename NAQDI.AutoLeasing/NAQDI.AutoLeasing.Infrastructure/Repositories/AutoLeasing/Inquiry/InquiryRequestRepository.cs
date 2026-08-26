using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using NAQDI.AutoLeasing.Core.Global;
using NAQDI.AutoLeasing.Infrastructure.Data;
using NAQDI.AutoLeasing.Infrastructure.Repositories.Base;
using System.Linq.Dynamic.Core;
using System.Linq;
using NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Inquiry;
using NAQDI.AutoLeasing.Core.Repositories.AutoLeasing.Inquiry;

namespace NAQDI.AutoLeasing.Infrastructure.Repositories.AutoLeasing.Inquiry
{
    public class InquiryRequestRepository : Repository<InquiryRequest>, IInquiryRequestRepository
    {
        private readonly DbSet<InquiryRequest> _dbSet;
        private readonly GlobalInfo _globalInfo;

        public InquiryRequestRepository(NaqdiAutoLeasingContext econtext, GlobalInfo globalInfo) : base(econtext)
        {
            _dbSet = Context.Set<InquiryRequest>();
            this._globalInfo = globalInfo;
        }

        public async Task<InquiryRequest> GetFirstOrDefault(string external, string clientId)
        {
            return await Context.InquiryRequest.Where(p => p.ClientId == clientId && p.ExternalId == external).Include(x=>x.VehicleMaker).Include(x=>x.VehicleModel).FirstOrDefaultAsync();
        }
        public async Task<InquiryRequest> GetFirstOrDefault(string external)
        {
            return await Context.InquiryRequest.Include(x => x.VehicleModel).Include(y => y.VehicleMaker).Where(p => p.ExternalId == external).FirstOrDefaultAsync();
        }
        public async Task<InquiryRequest> GetInquiryRequestByProductID(int productId , string clientId)
        {
            return await Context.InquiryRequest.Where(p => p.ClientId == clientId && p.ProductTypeId == productId)
                .OrderByDescending(x=>x.CreateDate).FirstOrDefaultAsync();
        }

        public async Task<InquiryRequest> GetLastInquiryForClient(string clientId)
        {
            return await Context.InquiryRequest.Where(p => p.ClientId == clientId)
                .OrderBy(x => x.CreateDate)
                .FirstOrDefaultAsync();
        }
        public async Task<InquiryRequest> GetLastInquiryWithRelatedDataForClient(string clientId)
        {
            return await Context.InquiryRequest.Include(x => x.VehicleModel).Include(y => y.VehicleMaker).Where(p => p.ClientId == clientId)
                .OrderByDescending(x => x.CreateDate)
                .FirstOrDefaultAsync();
        }
    }


}

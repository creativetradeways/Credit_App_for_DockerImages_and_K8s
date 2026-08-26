using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using NAQDI.PropertyLoan.Core.Global;
using NAQDI.PropertyLoan.Infrastructure.Data;
using NAQDI.PropertyLoan.Infrastructure.Repositories.Base;
using System.Linq;
using NAQDI.PropertyLoan.Core.Entities.PropertyLoan.Funding;
using NAQDI.PropertyLoan.Core.Repositories.PropertyLoan.Funding;

namespace NAQDI.PropertyLoan.Infrastructure.Repositories.PropertyLoan.Funding
{
    public class FundingResponseAttachmentRepository : Repository<FundingResponseAttachment>, IFundingResponseAttachmentRepository
    {
        private readonly DbSet<FundingResponseAttachment> _dbSet;
        private readonly GlobalInfo _globalInfo;

        public FundingResponseAttachmentRepository(NaqdiPropertyLoanContext econtext, GlobalInfo globalInfo) : base(econtext)
        {
            _dbSet = Context.Set<FundingResponseAttachment>();
            this._globalInfo = globalInfo;
        }


        public async Task<FundingResponseAttachment> GetFirstOrDefault(long fundingResId, long code)
        {
            return await Context.FundingResponseAttachment.Where(p => p.FundingResponseId == fundingResId && p.AttachmentCode == code).FirstOrDefaultAsync();

        }
    }
}

using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using NAQDI.CreditCard.Core.Global;
using NAQDI.CreditCard.Infrastructure.Data;
using NAQDI.CreditCard.Infrastructure.Repositories.Base;
using System.Linq;
using NAQDI.CreditCard.Core.Entities.CreditCard.Funding;
using NAQDI.CreditCard.Core.Repositories.CreditCard.Funding;

namespace NAQDI.CreditCard.Infrastructure.Repositories.CreditCard.Funding
{
    public class FundingResponseAttachmentRepository : Repository<FundingResponseAttachment>, IFundingResponseAttachmentRepository
    {
        private readonly DbSet<FundingResponseAttachment> _dbSet;
        private readonly GlobalInfo _globalInfo;

        public FundingResponseAttachmentRepository(NaqdiCreditCardContext econtext, GlobalInfo globalInfo) : base(econtext)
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

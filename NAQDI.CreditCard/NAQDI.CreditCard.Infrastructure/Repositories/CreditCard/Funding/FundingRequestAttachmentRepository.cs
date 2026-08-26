using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using NAQDI.CreditCard.Core.Global;
using NAQDI.CreditCard.Infrastructure.Data;
using NAQDI.CreditCard.Infrastructure.Repositories.Base;
using NAQDI.CreditCard.Core.Entities.CreditCard.Funding;
using NAQDI.CreditCard.Core.Repositories.CreditCard.Funding;

namespace NAQDI.CreditCard.Infrastructure.Repositories.CreditCard.Funding
{
    public class FundingRequestAttachmentRepository : Repository<FundingRequestAttachment>, IFundingRequestAttachmentRepository
    {
        private readonly DbSet<FundingRequestAttachment> _dbSet;
        private readonly GlobalInfo _globalInfo;

        public FundingRequestAttachmentRepository(NaqdiCreditCardContext econtext, GlobalInfo globalInfo) : base(econtext)
        {
            _dbSet = Context.Set<FundingRequestAttachment>();
            this._globalInfo = globalInfo;
        }

        public async Task<FundingRequestAttachment> GetFirstOrDefault()
        {
            return null;
        }
    }
}

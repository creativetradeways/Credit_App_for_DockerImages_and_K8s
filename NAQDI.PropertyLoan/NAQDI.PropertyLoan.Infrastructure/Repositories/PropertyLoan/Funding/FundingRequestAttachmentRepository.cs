using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using NAQDI.PropertyLoan.Core.Global;
using NAQDI.PropertyLoan.Infrastructure.Data;
using NAQDI.PropertyLoan.Infrastructure.Repositories.Base;
using NAQDI.PropertyLoan.Core.Entities.PropertyLoan.Funding;
using NAQDI.PropertyLoan.Core.Repositories.PropertyLoan.Funding;

namespace NAQDI.PropertyLoan.Infrastructure.Repositories.PropertyLoan.Funding
{
    public class FundingRequestAttachmentRepository : Repository<FundingRequestAttachment>, IFundingRequestAttachmentRepository
    {
        private readonly DbSet<FundingRequestAttachment> _dbSet;
        private readonly GlobalInfo _globalInfo;

        public FundingRequestAttachmentRepository(NaqdiPropertyLoanContext econtext, GlobalInfo globalInfo) : base(econtext)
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

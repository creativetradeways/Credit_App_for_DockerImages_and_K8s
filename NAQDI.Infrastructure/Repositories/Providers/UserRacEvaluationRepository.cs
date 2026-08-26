using Microsoft.EntityFrameworkCore;
using CREDIT.Core;
using CREDIT.Core.Entities.Providers;
using CREDIT.Core.Global;
using CREDIT.Infrastructure.Data;
using CREDIT.Infrastructure.Repositories.Base;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;
using CREDIT.Core.Repositories.Providers;

namespace CREDIT.Infrastructure.Repositories.Providers
{
    public class UserRacEvaluationRepository : Repository<UserRacEvaluation>, IUserRacEvaluationRepository
    {
        private readonly DbSet<UserRacEvaluation> _dbSet;
        private readonly GlobalInfo _globalInfo;

        public UserRacEvaluationRepository(NaqdiContext context, GlobalInfo globalInfo) : base(context)
        {
            _dbSet = Context.Set<UserRacEvaluation>();
            _globalInfo = globalInfo;
        }

        public async Task<UserRacEvaluation> GetByInquiryAndProviderAsync(
            long inquiryId,
            long providerId,
            CancellationToken token)
        {
            return await _dbSet
                .Include(x => x.RacCriteria)
                .Include(x => x.InquiryRequest)
                .Include(x => x.ProductType)
                .FirstOrDefaultAsync(x =>
                    x.InquiryId == inquiryId &&
                    x.ProviderId == providerId &&
                    !x.IsDeleted,
                    token);
        }

        public async Task<List<UserRacEvaluation>> GetByInquiryAsync(
            long inquiryId,
            CancellationToken token)
        {
            return await _dbSet
                .Include(x => x.RacCriteria)
                .Include(x => x.Provider)
                .Where(x => x.InquiryId == inquiryId && !x.IsDeleted)
                .ToListAsync(token);
        }
    }
}

using CREDIT.Core.Entities.Providers;
using CREDIT.Core.Repositories.Base;
using System.Threading.Tasks;
using System.Threading;
using System.Collections.Generic;

namespace CREDIT.Core.Repositories.Providers
{
    public interface IUserRacEvaluationRepository : IRepository<UserRacEvaluation>
    {
        Task<UserRacEvaluation> GetByInquiryAndProviderAsync(
            long inquiryId,
            long providerId,
            CancellationToken token);
        Task<List<UserRacEvaluation>> GetByInquiryAsync(
            long inquiryId,
            CancellationToken token);
    }
}

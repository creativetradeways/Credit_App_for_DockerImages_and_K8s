using CREDIT.Core.Entities.Providers;
using CREDIT.Core.Repositories.Base;
using System.Threading.Tasks;
using System.Threading;
using System.Collections.Generic;

namespace CREDIT.Core.Repositories.Providers
{
    public interface IRacCriteriaRepository : IRepository<RacCriteria>
    {
        Task<RacCriteria> GetByIdAsync(long id, CancellationToken token);
        Task<RacCriteria> GetByNationalityAndSectorAsync(
            long providerId,
            int jobSectorId,
            bool isSaudi,
            int productTypeId,
            CancellationToken token);
        Task<RacCriteria> GetByNationalitySalaryAndSectorAsync(
            long providerId,
            int jobSectorId,
            bool isSaudi,
            int productTypeId,
            decimal salary,
            CancellationToken token);
        Task<List<RacCriteria>> GetAllByProviderAsync(
            long providerId,
            CancellationToken token);
        Task<bool> IsDuplicateRacCriteriaAsync(
            RacCriteria request,
            bool isAdding,
            CancellationToken token);
        Task<RacCriteria> GetByNationalitySalaryAndMilitarySectorAsync(
            long providerId,
            int jobSectorId,
            int miltiaryRankCode,
            bool isSaudi,
            int productTypeId,
            decimal salary,
            CancellationToken token);
        Task<RacCriteria> GetByNationalityAndMilitarySectorAsync(
            long providerId,
            int jobSectorId,
            int miltiaryRankCode,
            bool isSaudi,
            int productTypeId,
            CancellationToken token);
    }
}

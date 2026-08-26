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
    public class RacCriteriaRepository : Repository<RacCriteria>, IRacCriteriaRepository
    {
        private readonly DbSet<RacCriteria> _dbSet;
        private readonly GlobalInfo _globalInfo;

        public RacCriteriaRepository(NaqdiContext context, GlobalInfo globalInfo) : base(context)
        {
            _dbSet = Context.Set<RacCriteria>();
            _globalInfo = globalInfo;
        }

        public async Task<RacCriteria> GetByIdAsync(long id, CancellationToken token)
        {
            return await _dbSet
                .Include(x => x.Provider)
                .Include(x => x.JobSector)
                .Include(x => x.ProductType)
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted, token);
        }

        public async Task<RacCriteria> GetByNationalityAndSectorAsync(
            long providerId,
            int jobSectorId,
            bool isSaudi,
            int productTypeId,
            CancellationToken token)
        {
            return await _dbSet
                .Include(x => x.Provider)
                .Include(x => x.JobSector)
                .Include(x => x.ProductType)
                .FirstOrDefaultAsync(x =>
                    x.ProviderId == providerId &&
                    x.JobSectorId == jobSectorId &&
                    x.IsSaudi == isSaudi &&
                    x.ProductTypeId == productTypeId &&
                    x.IsActive &&
                    !x.IsDeleted,
                    token);
        }

        public async Task<RacCriteria> GetByNationalitySalaryAndSectorAsync(
            long providerId,
            int jobSectorId,
            bool isSaudi,
            int productTypeId,
            decimal salary,
            CancellationToken token)
        {
            //return await _dbSet
            //    .Include(x => x.Provider)
            //    .Include(x => x.JobSector)
            //    .Include(x => x.ProductType)
            //    .Where(x => x.MinSalary >= salary)
            //    .OrderBy(x => x.MinSalary)
            //    .FirstOrDefaultAsync(x =>
            //        x.ProviderId == providerId &&
            //        x.JobSectorId == jobSectorId &&
            //        x.IsSaudi == isSaudi &&
            //        x.ProductTypeId == productTypeId &&
            //        x.IsActive &&
            //        !x.IsDeleted,
            //        token);
            return await _dbSet
                         .Include(x => x.Provider)
                         .Include(x => x.JobSector)
                         .Include(x => x.ProductType)
                         .Where(x =>
                             x.ProviderId == providerId &&
                             x.JobSectorId == jobSectorId &&
                             x.IsSaudi == isSaudi &&
                             x.ProductTypeId == productTypeId &&
                             x.IsActive &&
                             !x.IsDeleted &&
                             x.MinSalary >= salary)
                         .OrderBy(x => x.MinSalary)
                         .FirstOrDefaultAsync(token);
        }
        public async Task<RacCriteria> GetByNationalityAndMilitarySectorAsync(
            long providerId,
            int jobSectorId,
            int miltiaryRankCode,
            bool isSaudi,
            int productTypeId,
            CancellationToken token)
        {
            return await _dbSet
                .Include(x => x.Provider)
                .Include(x => x.JobSector)
                .Include(x => x.ProductType)
                .FirstOrDefaultAsync(x =>
                    x.ProviderId == providerId &&
                    x.JobSectorId == jobSectorId &&
                    x.IsSaudi == isSaudi &&
                    x.ProductTypeId == productTypeId &&
                    x.MilitaryJobTitleId == miltiaryRankCode &&
                    x.IsActive &&
                    !x.IsDeleted,
                    token);
        }
        public async Task<RacCriteria> GetByNationalitySalaryAndMilitarySectorAsync(
            long providerId,
            int jobSectorId,
            int miltiaryRankCode,
            bool isSaudi,
            int productTypeId,
            decimal salary,
            CancellationToken token)
        {
            return await _dbSet
                .Include(x => x.Provider)
                .Include(x => x.JobSector)
                .Include(x => x.ProductType)
                .Where(x =>
                    x.ProviderId == providerId &&
                    x.JobSectorId == jobSectorId &&
                    x.IsSaudi == isSaudi &&
                    x.ProductTypeId == productTypeId &&
                    x.MilitaryJobTitleId == miltiaryRankCode &&
                    x.IsActive &&
                    !x.IsDeleted &&
                    x.MinSalary >= salary)
                .OrderBy(x => x.MinSalary)
                .FirstOrDefaultAsync(
                    token);
        }

        public async Task<List<RacCriteria>> GetAllByProviderAsync(
            long providerId,
            CancellationToken token)
        {
            return await _dbSet
                .Include(x => x.Provider)
                .Include(x => x.JobSector)
                .Include(x => x.ProductType)
                .Where(x => x.ProviderId == providerId && !x.IsDeleted)
                .OrderByDescending(x => x.Version)
                .ThenByDescending(x => x.CreateDate)
                .ToListAsync(token);
        }

        public async Task<bool> IsDuplicateRacCriteriaAsync(
            RacCriteria request,
            bool isAdding,
            CancellationToken token)
        {
            bool exists = await _dbSet
                .Where(rc =>
                    (isAdding ? true : rc.Id != request.Id) &&
                    rc.ProviderId == request.ProviderId &&
                    rc.JobSectorId == request.JobSectorId &&
                    rc.MilitaryJobTitleId==request.MilitaryJobTitleId &&
                    rc.IsSaudi == request.IsSaudi &&
                    rc.ProductTypeId == request.ProductTypeId &&
                    !rc.IsDeleted)
                .AnyAsync(token);

            return exists;
        }
    }
}

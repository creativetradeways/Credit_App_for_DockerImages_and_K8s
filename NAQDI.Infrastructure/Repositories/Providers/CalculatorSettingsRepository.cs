using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Core;
using CREDIT.Core.Dto;
using CREDIT.Core.Dto.NQDI.Provider;
using CREDIT.Core.Entities.Lookups;
using CREDIT.Core.Entities.Providers;
using CREDIT.Core.Enum;
using CREDIT.Core.Global;
using CREDIT.Core.Repositories.Funding;
using CREDIT.Core.Repositories.Providers;
using CREDIT.Infrastructure.Data;
using CREDIT.Infrastructure.Repositories.Base;
using Microsoft.EntityFrameworkCore;

namespace CREDIT.Infrastructure.Repositories.Providers
{

    public class CalculatorSettingsRepository : Repository<CalculatorSettings>, ICalculatorSettingsRepository
    {
        private readonly DbSet<CalculatorSettings> _dbSet;
        private readonly GlobalInfo _globalInfo;
        private readonly AppSettingsConfiguration _settings;
        public CalculatorSettingsRepository(NaqdiContext econtext, GlobalInfo globalInfo,
            AppSettingsConfiguration settings) : base(econtext)
        {
            _dbSet = Context.Set<CalculatorSettings>();
            _globalInfo = globalInfo;
            _globalInfo = globalInfo;
            _settings = settings;
        }

        public async Task<List<CalculatorSettings>> GetCalculaterSettingsByProviderId(long providerId, CancellationToken token)
        {
            return await _dbSet.Include(x => x.CalculatorSettingsMilitaryJobTitles).ThenInclude(x => x.MilitaryJobTitle)
                .Where(x => x.ProviderId == providerId)
                .ToListAsync(token);
        }
        //public async Task<bool> IsDuplicateCalculatorSettings(CalculatorSettings request, CancellationToken token)
        //{
        //    var militaryTitles = request.CalculatorSettingsMilitaryJobTitles?.Select(x => x.MilitaryJobTitleId).ToList() ?? new List<int>();
        //    bool exists = await _dbSet.Where(cs =>
        //            cs.Id != request.Id &&
        //            cs.ProviderId == request.ProviderId &&
        //            cs.JobSectorId == request.JobSectorId &&
        //            cs.ClientTypeId == request.ClientTypeId &&
        //            cs.FromSalaryRange <= request.ToSalaryRange &&
        //            cs.ToSalaryRange >= request.FromSalaryRange &&
        //            //cs.Pl_FlatRate == request.Pl_FlatRate &&
        //            //cs.Al_FlatRate == request.Al_FlatRate &&
        //            //cs.Ml_FlatRate == request.Ml_FlatRate &&
        //            !cs.CalculatorSettingsMilitaryJobTitles
        //                .Select(x => x.MilitaryJobTitleId)
        //                .Except(militaryTitles)
        //                .Any()
        //            &&
        //            !militaryTitles
        //                .Except(cs.CalculatorSettingsMilitaryJobTitles
        //                    .Select(x => x.MilitaryJobTitleId))
        //                .Any()
        //        )
        //        .AnyAsync(token);
        //    return exists;
        //}
        //public async Task<bool> IsDuplicateCalculatorSettings(CalculatorSettings request,CancellationToken token)
        //{
        //    var militaryTitles = request.CalculatorSettingsMilitaryJobTitles?
        //        .Select(x => x.MilitaryJobTitleId)
        //        .Distinct()
        //        .ToHashSet() ?? new HashSet<int>();

        //    var candidates = await _dbSet
        //        .AsNoTracking()
        //        .Include(x => x.CalculatorSettingsMilitaryJobTitles)
        //        .Where(cs =>
        //            cs.Id != request.Id &&
        //            cs.ProviderId == request.ProviderId &&
        //            cs.JobSectorId == request.JobSectorId &&
        //            cs.ClientTypeId == request.ClientTypeId &&
        //            cs.FromSalaryRange <= request.ToSalaryRange &&
        //            cs.ToSalaryRange >= request.FromSalaryRange)
        //        .ToListAsync(token);

        //    return candidates.Any(cs =>
        //    {
        //        var existingTitles = cs.CalculatorSettingsMilitaryJobTitles
        //            .Select(x => x.MilitaryJobTitleId)
        //            .Distinct()
        //            .ToHashSet();

        //        return existingTitles.SetEquals(militaryTitles);
        //    });
        //}

        public async Task<bool> IsDuplicateCalculatorSettings(
    CalculatorSettings request,
    CancellationToken token)
        {
            var militaryTitles = request.CalculatorSettingsMilitaryJobTitles?
                .Select(x => x.MilitaryJobTitleId)
                .Distinct()
                .ToList() ?? new List<int>();

            return await _dbSet.AnyAsync(cs =>
                cs.Id != request.Id &&
                cs.ProviderId == request.ProviderId &&
                cs.JobSectorId == request.JobSectorId &&
                cs.ClientTypeId == request.ClientTypeId &&
                cs.FromSalaryRange <= request.ToSalaryRange &&
                cs.ToSalaryRange >= request.FromSalaryRange
                &&
                cs.CalculatorSettingsMilitaryJobTitles
                    .Any(mt => militaryTitles.Contains(mt.MilitaryJobTitleId))
                , token);
        }
        public async Task<CalculatorSettings> GetCalculatorSettingsRecordById(long id, CancellationToken token)
        {
            return await _dbSet.Include(x => x.CalculatorSettingsMilitaryJobTitles).SingleOrDefaultAsync(x => x.Id == id, token);
        }

        public async Task<CalculatorSettings> GetCalculatorSettingsRecordByAllFactors(long providerId, long jobSectorId, decimal salary, long clientTypeId, long? militaryJobTitleId, CancellationToken token)
        {
            var query = _dbSet.Where(x =>
               x.ProviderId == providerId
               && x.JobSectorId == jobSectorId
               && salary >= x.FromSalaryRange
               && salary <= x.ToSalaryRange
               && x.ClientTypeId == clientTypeId);

            if (jobSectorId == (long)JobSectorEnum.Military && militaryJobTitleId.HasValue)
            {
                var titleId = militaryJobTitleId.Value;

                query = query.Where(x =>
                    x.CalculatorSettingsMilitaryJobTitles.Any(
                        m => m.MilitaryJobTitleId == titleId));
            }

            return await query.SingleOrDefaultAsync(token);
        }
    }
}



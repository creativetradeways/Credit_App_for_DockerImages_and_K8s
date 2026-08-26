using Microsoft.EntityFrameworkCore;
using CREDIT.Core;
using CREDIT.Core.Entities.Providers;
using CREDIT.Core.Global;
using CREDIT.Infrastructure.Data;
using CREDIT.Infrastructure.Repositories.Base;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq.Dynamic.Core;
using System.Linq;
using CREDIT.Core.Dto;
using CREDIT.Core.Dto.NQDI.Provider;
using CREDIT.Core.Repositories.Providers;

namespace CREDIT.Infrastructure.Repositories.Providers
{

    public class CreditAssessmentRepository : Repository<CreditAssessment>, ICreditAssessmentRepository
    {
        private readonly DbSet<CreditAssessment> _dbSet;
        private readonly GlobalInfo _globalInfo;
        private readonly AppSettingsConfiguration _settings;

        public CreditAssessmentRepository(NaqdiContext econtext, GlobalInfo globalInfo,
            AppSettingsConfiguration settings) : base(econtext)
        {
            _dbSet = Context.Set<CreditAssessment>();
            _globalInfo = globalInfo;
            _globalInfo = globalInfo;
            _settings = settings;
        }

        public async Task<CreditAssessment> GetById(long id, CancellationToken token)
        {
            return await _dbSet.FirstOrDefaultAsync(x => x.Id == id, token);

        }

        public async Task<List<CreditAssessmentDTO>> GetCreditAssessmentsByProviderType(
            int ProviderTypeId,
            bool isSaudi,
            int productTypeId,
            bool isGovernment,
            CancellationToken token)
        {
            return await
            (from c in _dbSet
             where
              c.Provider.ProviderTypeId == ProviderTypeId &&
              c.ProductTypeId == productTypeId &&
              c.IsSaudi == isSaudi &&
              c.CreditAssessmentJobSectors.Any(x => x.JobSector.IsGovernment == isGovernment)
             select new CreditAssessmentDTO
             {
                 CreditAssessment = c,
                 CreditAssessmentJobSectors = c.CreditAssessmentJobSectors.ToList(),
                 CreditAssessmentMilitaryJobTitles = c.CreditAssessmentMilitaryJobTitles.ToList()

             }).ToListAsync(token);
        }

        public async Task<List<CreditAssessmentDTO>> GetCreditAssessmentsByProvider(
            long ProviderId,
            bool isSaudi,
            int productTypeId,
            bool isGovernment,
            bool isAccreditedEmployer,
            CancellationToken token)
        {
            return await
            (from c in _dbSet
             where
              c.Provider.Id == ProviderId &&
              c.ProductTypeId == productTypeId &&
              c.IsSaudi == isSaudi &&
              c.IsEmployerAccreditedWithBank == isAccreditedEmployer &&
              c.CreditAssessmentJobSectors.Any(x => x.JobSector.IsGovernment == isGovernment)
             select new CreditAssessmentDTO
             {
                 CreditAssessment = c,
                 CreditAssessmentJobSectors = c.CreditAssessmentJobSectors.ToList(),
                 CreditAssessmentMilitaryJobTitles = c.CreditAssessmentMilitaryJobTitles.ToList()
             }).AsNoTracking().ToListAsync(token);
        }
        public async Task<List<CreditAssessmentDTO>> GetPropertyFinanceCreditAssessmentsByProvider(
            long ProviderId,
            bool isSaudi,
            int productTypeId,
            bool isGovernment,
            bool isSupportedFinance,
            bool isAccreditedEmployer,
            CancellationToken token)
        {
            return await
            (from c in _dbSet
             where
              c.Provider.Id == ProviderId &&
              c.ProductTypeId == productTypeId &&
              c.IsSaudi == isSaudi &&
              c.IsSupportedFinance == isSupportedFinance &&
              c.CreditAssessmentJobSectors.Any(x => x.JobSector.IsGovernment == isGovernment)
             select new CreditAssessmentDTO
             {
                 CreditAssessment = c,
                 CreditAssessmentJobSectors = c.CreditAssessmentJobSectors.ToList(),
                 CreditAssessmentMilitaryJobTitles = c.CreditAssessmentMilitaryJobTitles.ToList()

             }).AsNoTracking().ToListAsync(token);
        }

        public async Task<bool> IsDuplicateCreditAssessmentAsync(CreditAssessment request, bool isAdding, CancellationToken token)
        {
            var militaryTitles = request.CreditAssessmentMilitaryJobTitles?.Select(x => x.MilitaryJobTitleId).ToList() ?? new List<int>();

            bool exists = await _dbSet
            .Where(ca =>
                (isAdding ? true : ca.Id != request.Id) &&
                ca.NameAr == request.NameAr &&
                ca.NameEn == request.NameEn &&
                ca.ProviderId == request.ProviderId &&
                ca.ProductTypeId == request.ProductTypeId &&
                ca.ClientIdTypeId == request.ClientIdTypeId &&
                ca.MinLoanAmount == request.MinLoanAmount &&
                ca.MaxLoanAmount == request.MaxLoanAmount &&
                ca.MinSalary == request.MinSalary &&
                ca.MinFinancingPeriodMonths == request.MinFinancingPeriodMonths &&
                //ca.DPR == request.DPR &&
                ca.MinAgeYears == request.MinAgeYears &&
                ca.MaxAgeYears == request.MaxAgeYears &&
                ca.MinWorkingMonths == request.MinWorkingMonths &&
                ca.MinSimahScore == request.MinSimahScore &&
                ca.IsSaudi == request.IsSaudi &&
                !ca.IsDeleted &&
                ca.CreditAssessmentJobSectors.Count == request.CreditAssessmentJobSectors.Count &&
                ca.CreditAssessmentJobSectors.All(js => request.CreditAssessmentJobSectors.Select(x => x.JobSectorId).Contains(js.JobSectorId)) &&
                ca.CreditAssessmentMilitaryJobTitles.Count == militaryTitles.Count &&
                ca.CreditAssessmentMilitaryJobTitles.All(mt => militaryTitles.Contains(mt.MilitaryJobTitleId))
            )
            .AnyAsync(token);
            return exists;

        }

        public async Task<PagingOutput<CreditAssessmentDTO>> GetAllCreditAssessmentsWithRelatedData(int providerId, int pageNumber, int pageSize, CancellationToken token)
        {
            var query = _dbSet
                .Where(ca => !ca.IsDeleted && ca.ProviderId == providerId)
                .Include(ca => ca.Provider)
                .Include(ca => ca.ProductType)
                .Include(ca => ca.ClientIdType)
                .Include(ca => ca.CreditAssessmentJobSectors).ThenInclude(cajs => cajs.JobSector)
                .Include(ca => ca.CreditAssessmentMilitaryJobTitles).ThenInclude(x => x.MilitaryJobTitle);

            if (query == null)
                return null;

            var totalCount = await query.CountAsync(token);
            var criteriaPages = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(token);

            var result = criteriaPages.Select(ca => new CreditAssessmentDTO
            {
                CreditAssessment = ca,
                CreditAssessmentJobSectors = ca.CreditAssessmentJobSectors.ToList(),
                CreditAssessmentMilitaryJobTitles = ca.CreditAssessmentMilitaryJobTitles.ToList()
            }).ToList();

           
            return new PagingOutput<CreditAssessmentDTO>
            {
                Total = totalCount,
                Result = result
            };
        }

        public async Task<CreditAssessmentDTO> GetCreditAssessmentDetailsById(int id, CancellationToken token)
        {
            var query = await _dbSet
                .Where(ca => ca.Id == id && !ca.IsDeleted)
                .Include(ca => ca.Provider)
                .Include(ca => ca.ProductType)
                .Include(ca => ca.ClientIdType)
                .Include(ca => ca.CreditAssessmentJobSectors).ThenInclude(cajs => cajs.JobSector)
                .Include(ca => ca.CreditAssessmentMilitaryJobTitles).ThenInclude(x => x.MilitaryJobTitle)
                .FirstOrDefaultAsync(token);

            if (query == null)
                return null;

            var result = new CreditAssessmentDTO
            {
                CreditAssessment = query,
                CreditAssessmentJobSectors = query.CreditAssessmentJobSectors.ToList(),
                CreditAssessmentMilitaryJobTitles = query.CreditAssessmentMilitaryJobTitles.ToList()
            };

            return result;
        }


        //public async Task<(List<CreditAssessment> result, int totalCount)> GetPaginatedAndSortedCreditAssessments(
        //	IQueryable<CreditAssessment> query,
        //	int pageNumber,
        //	int pageSize,
        //	string orderByField,
        //	string orderType,
        //	CancellationToken token)
        //{
        //	if (!string.IsNullOrEmpty(orderByField))
        //	{
        //		var propertyInfo = typeof(CreditAssessment).GetProperty(orderByField);
        //		if (propertyInfo != null)
        //		{
        //			query = orderType.ToLower() == "asc"
        //				? query.OrderBy(x => propertyInfo.GetValue(x, null))
        //				: query.OrderByDescending(x => propertyInfo.GetValue(x, null));
        //		}
        //	}

        //	var totalCount = await query.CountAsync(token);

        //	var paginatedResult = await query
        //		.Skip((pageNumber - 1) * pageSize)
        //		.Take(pageSize)
        //		.ToListAsync(token);

        //	return (paginatedResult, totalCount);
        //}
    }
}



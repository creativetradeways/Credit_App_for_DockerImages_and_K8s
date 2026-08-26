using CREDIT.Core.Entities.Providers;
using CREDIT.Core.Repositories.Base;
using System.Threading.Tasks;
using System.Threading;
using System.Collections.Generic;
using CREDIT.Core.Dto;
using CREDIT.Core.Dto.NQDI.Provider;

namespace CREDIT.Core.Repositories.Providers
{
    public interface ICreditAssessmentRepository : IRepository<CreditAssessment>
    {
        Task<CreditAssessment> GetById(long id, CancellationToken token);
        Task<List<CreditAssessmentDTO>> GetCreditAssessmentsByProviderType(
            int ProviderTypeId,
            bool isSaudi,
            int productTypeId,
            bool isGovernment,
            CancellationToken token);
        Task<PagingOutput<CreditAssessmentDTO>> GetAllCreditAssessmentsWithRelatedData(int providerId, int pageNumber, int pageSize, CancellationToken token);
        Task<CreditAssessmentDTO> GetCreditAssessmentDetailsById(int id, CancellationToken token);
        Task<bool> IsDuplicateCreditAssessmentAsync(CreditAssessment request, bool isAdding, CancellationToken token);
        Task<List<CreditAssessmentDTO>> GetCreditAssessmentsByProvider(long ProviderId, bool isSaudi, int productTypeId, bool isGovernment, bool isAccreditedEmployer, CancellationToken token);
      Task<List<CreditAssessmentDTO>> GetPropertyFinanceCreditAssessmentsByProvider(
            long ProviderId,
            bool isSaudi,
            int productTypeId,
            bool isGovernment,
            bool isSupportedFinance,
            bool isAccreditedEmployer,
            CancellationToken token);
        //    Task<(List<CreditAssessment> result, int totalCount)> GetPaginatedAndSortedCreditAssessments(
        //IQueryable<CreditAssessment> query,
        //int pageNumber,
        //int pageSize,
        //string orderByField,
        //string orderType,
        //CancellationToken token);

    }
}
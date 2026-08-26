using CREDIT.Core.Dto.NQDI.Provider;
using CREDIT.Core.Entities.Funding;
using CREDIT.Core.Entities.Providers;
using CREDIT.Core.Repositories.Base;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Core.Repositories.Providers
{
    public interface IProviderCommissionRepository : IRepository<ProviderCommission>
    {

        Task<ProviderCommission> GetById(long id, CancellationToken token);
        Task<List<ProviderCommission>> GetByProviderId(long id, CancellationToken token);
        Task<ICollection<ProviderCommission>> GetAll();
        Task<ICollection<ProviderCommission>> GetAllAsync(ProviderCommissionPagingInputDto pagingInputDto, bool? isExport = null);
        Task<ProviderCommission> GetByAmountRangeandProductTypeId(FundingResponse userFunding, CancellationToken token);

    }
}

using CREDIT.Core.Entities.Providers;
using CREDIT.Core.Repositories.Base;
using System.Threading.Tasks;
using System.Threading;
using System.Collections.Generic;
using CREDIT.Core.Dto.NQDI.Provider;

namespace CREDIT.Core.Repositories.Providers
{
    public interface IProviderRepository : IRepository<Provider>
    {

        Task<Provider> GetById(long id, CancellationToken token);
        Task<List<Provider>> GetProvidersByType(int ProviderTypeID, CancellationToken token);

        Task<ICollection<Provider>> GetAll();
        Task<ICollection<Provider>> GetAllAsync(ProviderPagingInputDto pagingInputDto, bool? isExport = null);

    }
}
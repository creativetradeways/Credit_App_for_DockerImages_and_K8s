using CREDIT.Core.Entities.Lookups;
using CREDIT.Core.Repositories.Base;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Core.Repositories.Lookups
{
    public interface IProductTypeRepository : IRepository<ProductType>
    {
        Task<bool> GetProductByIdAsync(int id, CancellationToken token);

    }
}


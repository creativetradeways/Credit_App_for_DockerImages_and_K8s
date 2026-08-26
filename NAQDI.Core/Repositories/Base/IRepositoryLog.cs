using Newtonsoft.Json.Linq;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT. Core.Repositories.Base
{
    public interface IRepositoryLog<T> where T : class
    {
        Task<IReadOnlyList<T>> GetAllAsync(CancellationToken token);
        IQueryable<T> AsQueryable(CancellationToken token);
        Task<T> GetByIdAsync(long id,CancellationToken token);
        Task<T> AddAsync(T entity, CancellationToken token);
        Task DeleteAsync(T entity, CancellationToken token);
    }
}

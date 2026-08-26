using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Linq;
using System.Threading.Tasks;
using NAQDI.Core.Dto.IDto;

namespace NAQDI.Core.Repositories.Base
{

    public interface IRepository<T> where T : class
    {
        Task<Tuple<ICollection<T>, int>> GetAllAsync(IPagingInput pagingInputDto);
        Task<List<T>> GetAllAsync();
        Task<T> GetByIdAsync(long id);
        Task<T> GetByIdAsync(string id);
        Task<T> AddAsync(T entity);
        Task<IList<T>> AddRangeAsync(IList<T> entity);
        Task DeleteAsync(T entity);
        Task DeleteAsync(IEnumerable<T> entities);
        IQueryable<T> Find(Expression<Func<T, bool>> predicate,
             Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null,
             string includeProperties = "");
    }


}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Integration.Core.Dto.IDto;

namespace CREDIT.Integration.Core.Repositories.Base
{
    public interface IRepository<T> where T : class
    {
        Task<Tuple<ICollection<T>, int>> GetAllAsync(IPagingInputDto pagingInputDto, CancellationToken token);
        Task<List<T>> GetAllAsync(  CancellationToken token);

        Task<T> GetByIdAsync(long id, CancellationToken token);
        

        Task<T> AddAsync(T entity, CancellationToken token);
        Task<IList<T>> AddRangeAsync(IList<T> entity, CancellationToken token);
        Task DeleteAsync(T entity);
        Task DeleteAsync(IEnumerable<T> entities);
        IQueryable<T> Find(Expression<Func<T, bool>> predicate,  CancellationToken token,
      Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null,
      string includeProperties = "");

        Task<IList<T>> FindAsync(Expression<Func<T, bool>> predicate, CancellationToken token, Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null, string includeProperties = "");
        Task<T> FindFirstAsync(Expression<Func<T, bool>> predicate, CancellationToken token, Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null, string includeProperties = "");


    }
}

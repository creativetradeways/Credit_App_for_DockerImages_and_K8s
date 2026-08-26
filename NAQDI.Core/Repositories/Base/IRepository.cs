using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Linq;
using System.Threading.Tasks;
using CREDIT.Core.Dto.IDto;
using System.Threading;

namespace CREDIT. Core.Repositories.Base
{

    public interface IRepository<T> where T : class
    {
        Task<T> UpdateAsync(T entity, CancellationToken token);
		Task<Tuple<ICollection<T>, int>> GetAllAsync(IPagingInput pagingInputDto, CancellationToken token);
        Task<List<T>> GetAllAsync(CancellationToken token);
        Task<T> GetByIdAsync(long id, CancellationToken token);
        Task<T> GetByIdAsync(string id, CancellationToken token);
        Task<T> AddAsync(T entity, CancellationToken token);
        Task<IList<T>> AddRangeAsync(IList<T> entity, CancellationToken token);
        Task DeleteAsync(T entity, CancellationToken token);
        Task DeleteAsync(IEnumerable<T> entities, CancellationToken token);
        IQueryable<T> Find(Expression<Func<T, bool>> predicate, CancellationToken token, Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null, string includeProperties = "");

        Task<IList<T>> FindAsync(Expression<Func<T, bool>> predicate,CancellationToken token, Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null, string includeProperties = "" );
        Task<T> FindFirstAsync(Expression<Func<T, bool>> predicate, CancellationToken token, Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null, string includeProperties = "");
        Task<List<T>> GetAllWithNoTrackingAsync(CancellationToken token);
    }


}

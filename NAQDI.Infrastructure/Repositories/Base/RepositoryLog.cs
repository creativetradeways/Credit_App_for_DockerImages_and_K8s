using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using CREDIT.Core.Repositories.Base;
using CREDIT.Infrastructure.Data;

namespace CREDIT.Infrastructure.Repositories.Base
{
    public class RepositoryLog<T> : IRepositoryLog<T> where T : class
    {
        protected readonly NaqdiLogContext Context;
        private readonly DbSet<T> _dbSet;

        public RepositoryLog(NaqdiLogContext context)
        {
            Context = context;
            _dbSet = Context.Set<T>();
        }

        public async Task<T> AddAsync(T entity, CancellationToken token)
        {
            await _dbSet.AddAsync(entity);
            return entity;
        }

        public async Task DeleteAsync(T entity, CancellationToken token)
        {
            _dbSet.Remove(entity);
        }

        public async Task<IReadOnlyList<T>> GetAllAsync(CancellationToken token)
        {
            return await _dbSet.ToListAsync(token);
        }

        public async Task<T> GetByIdAsync(long id, CancellationToken token)
        {
            return await Context.Set<T>().FindAsync(id,token);
        }

        public IQueryable<T> AsQueryable(CancellationToken token)
        {
            return _dbSet.AsQueryable<T>();
        }
    }
}

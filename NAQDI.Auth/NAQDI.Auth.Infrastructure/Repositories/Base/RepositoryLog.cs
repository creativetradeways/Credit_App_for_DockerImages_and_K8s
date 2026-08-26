using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using CREDIT.Auth.Core.Repositories.Base;
using CREDIT.Auth.Infrastructure.Data;

namespace CREDIT.Auth.Infrastructure.Repositories.Base
{
    public class RepositoryLog<T> : IRepositoryLog<T> where T : class
    {
        protected readonly NAQDIAuthLogContext context;
        private readonly DbSet<T> dbSet;

        public RepositoryLog(NAQDIAuthLogContext _Context)
        {
            context = _Context;
            dbSet = context.Set<T>();
        }

        public async Task<T> AddAsync(T entity, CancellationToken token)
        {
            await dbSet.AddAsync(entity, token);
            return entity;
        }

        public async Task DeleteAsync(T entity, CancellationToken token)
        {
            dbSet.Remove(entity);
        }

        public async Task<IReadOnlyList<T>> GetAllAsync( CancellationToken token)
        {
            return await dbSet.ToListAsync(token);
        }

        public async Task<T> GetByIdAsync(long id, CancellationToken token)
        {
            return await context.Set<T>().FindAsync(new[] { id } ,  token);
        }

        public IQueryable<T> AsQueryable(  CancellationToken token)
        {
            return dbSet.AsQueryable<T>();
        }
    }
}

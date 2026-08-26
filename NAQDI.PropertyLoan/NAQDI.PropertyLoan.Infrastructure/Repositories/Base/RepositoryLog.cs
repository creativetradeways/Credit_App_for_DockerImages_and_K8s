using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using NAQDI.PropertyLoan.Core.Repositories.Base;
using NAQDI.PropertyLoan.Infrastructure.Data;

namespace NAQDI.PropertyLoan.Infrastructure.Repositories.Base
{
    public class RepositoryLog<T> : IRepositoryLog<T> where T : class
    {
        protected readonly NaqdiPropertyLoanLogContext Context;
        private readonly DbSet<T> _dbSet;

        public RepositoryLog(NaqdiPropertyLoanLogContext context)
        {
            Context = context;
            _dbSet = Context.Set<T>();
        }

        public async Task<T> AddAsync(T entity)
        {
            await _dbSet.AddAsync(entity);
            return entity;
        }

        public async Task DeleteAsync(T entity)
        {
            _dbSet.Remove(entity);
        }

        public async Task<IReadOnlyList<T>> GetAllAsync()
        {
            return await _dbSet.ToListAsync();
        }

        public async Task<T> GetByIdAsync(long id)
        {
            return await Context.Set<T>().FindAsync(id);
        }

        public IQueryable<T> AsQueryable()
        {
            return _dbSet.AsQueryable<T>();
        }
    }
}

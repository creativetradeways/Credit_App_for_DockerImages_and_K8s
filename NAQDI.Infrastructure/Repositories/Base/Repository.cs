using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using CREDIT.Core.Dto.IDto;
using CREDIT.Core.Entities.Base;
using CREDIT.Core.Repositories.Base;
using CREDIT.Infrastructure.Data;

namespace CREDIT.Infrastructure.Repositories.Base
{
    public class Repository<T> : IRepository<T> where T : class
    {
        protected readonly NaqdiContext Context;
        private readonly DbSet<T> _dbSet;

        public Repository(NaqdiContext econtext)
        {
            Context = econtext;
            _dbSet = Context.Set<T>();
        }
		public virtual async Task<T> UpdateAsync(T entity, CancellationToken token)
		{
		     _dbSet.Update(entity);
			await Context.SaveChangesAsync(token);
			return entity;
		}
		public virtual async Task<T> AddAsync(T entity, CancellationToken token)
        {
            await _dbSet.AddAsync(entity,token);
            return entity;
        }

        public virtual async Task<IList<T>> AddRangeAsync(IList<T> entity, CancellationToken token)
        {
            await _dbSet.AddRangeAsync(entity, token);
            return entity;
        }

        public virtual async Task DeleteAsync(T entity, CancellationToken token)
        {
            _dbSet.Remove(entity);
        }

        public virtual async Task DeleteAsync(IEnumerable<T> entities, CancellationToken token)
        {
            _dbSet.RemoveRange(entities);
        }

        public virtual async Task<Tuple<ICollection<T>, int>> GetAllAsync(IPagingInput pagingInputDto, CancellationToken token)
        {
            var query = _dbSet.AsQueryable();

            if (pagingInputDto.HiddenFilter != null)
            {
                query = query.Where(pagingInputDto.HiddenFilter);
            }

            if (pagingInputDto.Filter != null)
            {
                var props = typeof(T).GetProperties().Where(prop => Attribute.IsDefined(prop, typeof(FilterAttribute)));
                var condition = "";
                foreach (var p in props)
                {
                    condition = (condition == "" ? condition : condition + " || ") + p.Name + ".Contains(@0)";
                }

                query = query.Where(condition, pagingInputDto.Filter);
            }

            var order = query.OrderBy(pagingInputDto.OrderByField + " " + pagingInputDto.OrderType);

            var page = order.Skip((pagingInputDto.PageNumber * pagingInputDto.PageSize) - pagingInputDto.PageSize).Take(pagingInputDto.PageSize);

            var total = await query.CountAsync();

            return new Tuple<ICollection<T>, int>(await page.ToListAsync(), total);
        }

        public async Task<List<T>> GetAllWithNoTrackingAsync(CancellationToken token)
        {
            return await Context.Set<T>().AsNoTracking().ToListAsync(token);

        }
        public async Task<List<T>> GetAllAsync(CancellationToken token)
        {
             return await Context.Set<T>().ToListAsync(token);
            
        }

        public virtual async Task<T> GetByIdAsync(long id, CancellationToken token)
        {
            return await Context.Set<T>().FindAsync(new[] { id } , token);
        }

        public virtual async Task<T> GetByIdAsync(string id, CancellationToken token)
        {
            return await Context.Set<T>().FindAsync(new[] { id }, token);
        }

        private IQueryable<T> FindBase(Expression<Func<T, bool>> predicate, CancellationToken token, Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null, string includeProperties = "")
        {
            var query = Context.Set<T>().Where(predicate);
            foreach (var includeProperty in includeProperties.Split
               (new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
            {
                query = query.Include(includeProperty);
            }

            if (orderBy != null)
            {
                return orderBy(query);
            }
            else
            {
                return query;
            }
        }

        public virtual IQueryable<T> Find(Expression<Func<T, bool>> predicate, CancellationToken token, Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null, string includeProperties = "")
        {
            return FindBase(predicate,token, orderBy, includeProperties);
        }

        public virtual async Task<IList<T>> FindAsync(Expression<Func<T, bool>> predicate, CancellationToken token, Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null, string includeProperties = "")
        {
            var query = Context.Set<T>().AsNoTracking().Where(predicate);

            if (includeProperties != null)
            {
                foreach (var includeProperty in includeProperties.Split
                   (new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    query = query.Include(includeProperty);
                }
            }

            if (orderBy != null)
            {
                return await orderBy(query).ToListAsync(token);
            }
            else
            {
                return await query.ToListAsync(token);
            }
        }

        public virtual async Task<T> FindFirstAsync(Expression<Func<T, bool>> predicate, CancellationToken token, Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null, string includeProperties = "")
        {
            var query = Context.Set<T>().Where(predicate);
            foreach (var includeProperty in includeProperties.Split
               (new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
            {
                query = query.Include(includeProperty);
            }

            if (orderBy != null)
            {
                return await orderBy(query).FirstOrDefaultAsync(token);
            }
            else
            {
                return await query.FirstOrDefaultAsync(token);
            }
        }

    }
}

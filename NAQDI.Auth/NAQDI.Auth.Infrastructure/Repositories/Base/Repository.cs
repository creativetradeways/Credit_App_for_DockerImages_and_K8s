using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using CREDIT.Auth.Core.Dto.IDto;
using CREDIT.Auth.Core.Entities.Base;
using CREDIT.Auth.Core.Repositories.Base;
using CREDIT.Auth.Infrastructure.Data;
using CREDIT.Infrastructure.Data;

namespace CREDIT.Auth.Infrastructure.Repositories.Base
{
    public class Repository<T> : IRepository<T> where T : class
    {
        public readonly NAQDIAuthContext context;
        //public readonly NaqdiContext naqdiContext; 
        private readonly DbSet<T> dbSet;

        public Repository(NAQDIAuthContext _econtext) //,NaqdiContext _naqdiContext
        {
            context = _econtext;
            //naqdiContext = _naqdiContext;
            dbSet = context.Set<T>();
        }
        public virtual async Task<T> AddAsync(T entity, CancellationToken token)
        {
            await dbSet.AddAsync(entity, token);
            return entity;
        }

        public virtual async Task<IList<T>> AddRangeAsync(IList<T> entity, CancellationToken token)
        {
            await dbSet.AddRangeAsync(entity, token);
            return entity;
        }

        public virtual async Task DeleteAsync(T entity )
        {
            dbSet.Remove(entity );
        }

        public virtual async Task DeleteAsync(IEnumerable<T> entities )
        {
            dbSet.RemoveRange(entities);
        }

        public virtual async Task<Tuple<ICollection<T>, int>> GetAllAsync(IPagingInputDto pagingInputDto, CancellationToken token)
        {
            var query = dbSet
                .Include("TktCreateByUser")
                .Include("AssignedManager")
                .Include("AssignedUser")
                .AsQueryable();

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

            var total = await query.CountAsync(token);

            return new Tuple<ICollection<T>, int>(await page.ToListAsync(token), total);
        }

        public virtual async Task<List<T>> GetAllAsync( CancellationToken token)
        {
            return await context.Set<T>().ToListAsync(token);
        }

        public virtual async Task<T> GetByIdAsync(long id, CancellationToken token)
        {
            return await context.Set<T>().FindAsync(new[] { id }, token);
        }

        private IQueryable<T> FindBase(Expression<Func<T, bool>> predicate, CancellationToken token, Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null, string includeProperties = "")
        {
            var query = context.Set<T>().Where(predicate);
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
            var query = context.Set<T>().Where(predicate);
            foreach (var includeProperty in includeProperties.Split
               (new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
            {
                query = query.Include(includeProperty);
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
            var query = context.Set<T>().Where(predicate);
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

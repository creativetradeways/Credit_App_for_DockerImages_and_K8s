using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using NAQDI.PropertyLoan.Core.Dto.IDto;
using NAQDI.PropertyLoan.Core.Dto.PropertyLoan;
using NAQDI.PropertyLoan.Core.Entities.Base;
using NAQDI.PropertyLoan.Core.Repositories.Base;
using NAQDI.PropertyLoan.Infrastructure.Data;

namespace NAQDI.PropertyLoan.Infrastructure.Repositories.Base
{
    public class Repository<T> : IRepository<T> where T : class
    {
        protected readonly NaqdiPropertyLoanContext Context;
        private readonly DbSet<T> _dbSet;

        public Repository(NaqdiPropertyLoanContext econtext)
        {
            Context = econtext;
            _dbSet = Context.Set<T>();
        }
        public virtual async Task<T> AddAsync(T entity)
        {
            await _dbSet.AddAsync(entity);
            return entity;
        }

        public virtual async Task<IList<T>> AddRangeAsync(IList<T> entity)
        {
            await _dbSet.AddRangeAsync(entity);
            return entity;
        }

        public virtual async Task DeleteAsync(T entity)
        {
            _dbSet.Remove(entity);
        }

        public virtual async Task DeleteAsync(IEnumerable<T> entities)
        {
            _dbSet.RemoveRange(entities);
        }

        public virtual async Task<Tuple<ICollection<T>, int>> GetAllAsync(IPagingInput pagingInputDto)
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

        public async Task<List<T>> GetAllAsync()
        {
             return await Context.Set<T>().ToListAsync();
            
        }

        public virtual async Task<T> GetByIdAsync(long id)
        {
            return await Context.Set<T>().FindAsync(id);
        }

        public virtual async Task<T> GetByIdAsync(string id)
        {
            return await Context.Set<T>().FindAsync(id);
        }
        private IQueryable<T> FindBase(Expression<Func<T    , bool>> predicate,
        Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null,
            string includeProperties = "")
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
       
        public virtual IQueryable<T> Find(Expression<Func<T, bool>> predicate, Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null, string includeProperties = "")
        {
            return FindBase(predicate, orderBy, includeProperties);
        }

        //public Task<T> GetFirstOrDefaultAsync(Expression<Func<T, bool>> predicate = null)
        //{
        //    return dbSet.FirstOrDefaultAsync(predicate);

        //}

        //public virtual List<T> Find(Expression<Func<T, bool>> predicate, Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null, string includeProperties = "")
        //{
        //    return FindBaseAsync(predicate, orderBy, includeProperties).Result.ToList();
        //}
        //public virtual Task<List<T>> FindAsync(Expression<Func<T, bool>> predicate, Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null, string includeProperties = "")
        //{
        //    return FindBaseAsync(predicate, orderBy, includeProperties).Result.ToListAsync();
        //}

        //private async Task<IQueryable<T>> FindBaseAsync(Expression<Func<T, bool>> predicate,
        // Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null, string includeProperties = "")
        //{
        //    return await Task.Run(() =>
        //    {
        //        var query = dbSet.Where(predicate);
        //        foreach (var includeProperty in includeProperties.Split
        //           (new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
        //        {
        //            query = query.Include(includeProperty);
        //        }
        //        if (orderBy != null)
        //        {
        //            return orderBy(query);
        //        }
        //        else
        //        {
        //            return query;
        //        }
        //    });
        //}

        //public virtual IQueryable<T> AsQueryable()
        //{
        //    return dbSet.AsQueryable<T>();
        //}
    }
}



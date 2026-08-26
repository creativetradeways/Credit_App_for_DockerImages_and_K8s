using CREDIT.Core.Dto;
using CREDIT.Core.Dto.NQDI;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Linq;
using System.Threading;
using System.Threading.Tasks; 
namespace CREDIT.PropertyLoan.Application.Services.UseCases
{
    public interface IService<TEntity, TDto, TGetAllDto> 
        where TEntity : class
        where TDto : class
        where TGetAllDto : class
    {
        Task<PagingOutput<TGetAllDto>> GetAll(PagingInput pagingInputDto , CancellationToken token);
        Task<List<TGetAllDto>> GetAll(  CancellationToken token);

        Task<TDto> GetById(long id, CancellationToken token);
        Task Delete(long id, CancellationToken token);
        Task<TDto> Create(TDto input, CancellationToken token);
        Task<TDto> Update(TDto input, CancellationToken token);
        Task<List<TEntity>> FindAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken token);

	}

    public interface IService<TEntity, TDto, TUpdatDto, TGetAllDto>
    where TEntity : class
    where TDto : class
    where TUpdatDto : class
    where TGetAllDto : class
    {
        Task<PagingOutput<TGetAllDto>> GetAll(PagingInput pagingInputDto, CancellationToken token);
        Task<List<TGetAllDto>> GetAll( CancellationToken token);
        Task<TDto> GetById(long id, CancellationToken token);
        Task Delete(long id, CancellationToken token);
        Task<TDto> Create(TDto input, CancellationToken token);
        Task<TDto> Update(TUpdatDto input, CancellationToken token);
    }
}

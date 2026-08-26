using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Auth.Core.Dto.IDto;

namespace CREDIT.Auth.Application.Services.UseCases
{
    public interface IService<TEntity, TDto, TGetAllDto> 
        where TEntity : class
        where TDto : class
        where TGetAllDto : class
    {
        Task<PagingResultDto<TGetAllDto>> GetAll(PagingInputDto pagingInputDto, CancellationToken token);
        Task<TDto> GetById(long id, CancellationToken token);
        Task Delete(long id, CancellationToken token);
        Task<TDto> Create(TDto input, CancellationToken token);
        Task<TDto> Update(TDto input, CancellationToken token);
    }

    public interface IService<TEntity, TDto, TUpdatDto, TGetAllDto>
    where TEntity : class
    where TDto : class
    where TUpdatDto : class
    where TGetAllDto : class
    {
        Task<PagingResultDto<TGetAllDto>> GetAll(PagingInputDto pagingInputDto, CancellationToken token);
        Task<TDto> GetById(long id, CancellationToken token);
        Task Delete(long id, CancellationToken token);
        Task<TDto> Create(TDto input, CancellationToken token);
        Task<TDto> Update(TUpdatDto input, CancellationToken token);
    }
}

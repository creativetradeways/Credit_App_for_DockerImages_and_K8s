using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Auth.Application.Services.UseCases;
using CREDIT.Auth.Core.Dto.IDto;
using CREDIT.Auth.Core.Entities.Base;
using CREDIT.Auth.Core.Enum;
using CREDIT.Auth.Core.Global;
using CREDIT.Auth.Core.Repositories.Base;
using CREDIT.Auth.Core.UnitOfWork;

namespace CREDIT.Auth.Application.Services
{
    public class BaseService<TEntity, TDto, TGetAllDto> : IService<TEntity, TDto, TGetAllDto>
        where TEntity : class
        where TDto : EntityDto
        where TGetAllDto : class
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IRepository<TEntity> _repository;

        public BaseService(IUnitOfWork unitOfWork)
        {
            this._unitOfWork = unitOfWork;
            _repository = (IRepository<TEntity>)this._unitOfWork.GetRepositoryByName(typeof(TEntity).Name);

        }
         
        public virtual async Task<PagingResultDto<TGetAllDto>> GetAll(PagingInputDto pagingInputDto, CancellationToken token)
        {
            var result = await _repository.GetAllAsync(pagingInputDto, token);

            var list = Mapper.MapperObject.Mapper.Map<IList<TGetAllDto>>(result.Item1);

            var response = new PagingResultDto<TGetAllDto>
            {
                Result = list,
                Total = result.Item2
            };

            return response;
        }

        public virtual async Task<TDto> GetById(long id, CancellationToken token)
        {
            var entity = await _repository.GetByIdAsync(id, token);

            var response = Mapper.MapperObject.Mapper.Map<TDto>(entity);

            return response;
        }

        public virtual async Task Delete(long id, CancellationToken token)
        {
            var entity = await _repository.GetByIdAsync(id, token);

            if (entity == null)
                throw new AppException(AuthExceptionEnum.RecordNotExist);

            var isSoftDelete = typeof(TEntity).GetInterfaces().Any(x => x == typeof(ISoftDelete));

            if (isSoftDelete)
            {
                ((ISoftDelete)entity).IsDeleted = true;
            }
            else
            {
                await _repository.DeleteAsync(entity);
            }

            await _unitOfWork.CompleteAsync(token);
        }

        public virtual async Task<TDto> Create(TDto input, CancellationToken token)
        {
            var employeeEntitiy = Mapper.MapperObject.Mapper.Map<TEntity>(input);
            if (employeeEntitiy is null)
            {
                throw new AppException(AuthExceptionEnum.MapperIssue);
            }

            var newEmployee = await _repository.AddAsync(employeeEntitiy , token);
            await _unitOfWork.CompleteAsync(token);

            var response = Mapper.MapperObject.Mapper.Map<TDto>(newEmployee);
            return response;
        }

        public virtual async Task<TDto> Update(TDto input, CancellationToken token)
        {
            var entitiy = await _repository.GetByIdAsync(input.Id , token);

            if (entitiy == null)
                throw new AppException(AuthExceptionEnum.RecordNotExist);

            Mapper.MapperObject.Mapper.Map(input, entitiy, typeof(TDto), typeof(TEntity));

            await _unitOfWork.CompleteAsync(token);

            return input;
        }


    }

    public class BaseService<TEntity, TDto, TUpdatDto, TGetAllDto> : IService<TEntity, TDto, TUpdatDto, TGetAllDto>
    where TEntity : class
    where TDto : EntityDto
    where TUpdatDto : EntityDto
    where TGetAllDto : class
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IRepository<TEntity> _repository;

        public BaseService(IUnitOfWork unitOfWork)
        {
            this._unitOfWork = unitOfWork;
            _repository = (IRepository<TEntity>)this._unitOfWork.GetRepositoryByName(typeof(TEntity).Name);

        }
      
        public virtual async Task<PagingResultDto<TGetAllDto>> GetAll(PagingInputDto pagingInputDto, CancellationToken token)
        {
            var result = await _repository.GetAllAsync(pagingInputDto, token);

            var list = Mapper.MapperObject.Mapper.Map<IList<TGetAllDto>>(result.Item1);

            var response = new PagingResultDto<TGetAllDto>
            {
                Result = list,
                Total = result.Item2
            };

            return response;
        }

        public virtual async Task<TDto> GetById(long id, CancellationToken token)
        {
            var entity = await _repository.GetByIdAsync(id , token);

            var response = Mapper.MapperObject.Mapper.Map<TDto>(entity);

            return response;
        }

        public virtual async Task Delete(long id, CancellationToken token)
        {
            var entity = await _repository.GetByIdAsync(id , token);

            if (entity == null)
                throw new AppException(AuthExceptionEnum.RecordNotExist);

            var isSoftDelete = typeof(TEntity).GetInterfaces().Any(x => x == typeof(ISoftDelete));

            if (isSoftDelete)
            {
                ((ISoftDelete)entity).IsDeleted = true;
            }
            else
            {
                await _repository.DeleteAsync(entity);
            }

            await _unitOfWork.CompleteAsync(token);
        }

        public virtual async Task<TDto> Create(TDto input, CancellationToken token)
        {
            var employeeEntitiy = Mapper.MapperObject.Mapper.Map<TEntity>(input);
            if (employeeEntitiy is null)
            {
                throw new AppException(AuthExceptionEnum.MapperIssue);
            }

            var newEmployee = await _repository.AddAsync(employeeEntitiy, token);
            await _unitOfWork.CompleteAsync(token);

            var response = Mapper.MapperObject.Mapper.Map<TDto>(newEmployee);
            return response;
        }

        public virtual async Task<TDto> Update(TUpdatDto input, CancellationToken token)
        {
            var entitiy = await _repository.GetByIdAsync(input.Id , token);

            if (entitiy == null)
                throw new AppException(AuthExceptionEnum.RecordNotExist);

            Mapper.MapperObject.Mapper.Map(input, entitiy, typeof(TDto), typeof(TEntity));

            await _unitOfWork.CompleteAsync(token);

            var response = Mapper.MapperObject.Mapper.Map<TDto>(entitiy);

            return response;
        }
    }
}

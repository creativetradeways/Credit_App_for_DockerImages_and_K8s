using System.Threading.Tasks;
using CREDIT.Auth.Core.Repositories.Base;
using CREDIT.Auth.Application.Services.UseCases;
using CREDIT.Auth.Core.UnitOfWork;
using System.Threading;

namespace CREDIT.Auth.Application.Services
{
    public class LogService<TEntity> : ILogService<TEntity> where TEntity : class
    {
        private readonly IUnitOfWorkLog _unitOfWork;
         

        public LogService(IUnitOfWorkLog unitOfWork)
        {
            this._unitOfWork = unitOfWork; 
        }




        public virtual async Task Create(TEntity input, CancellationToken token)
        {
            IRepositoryLog<TEntity> repository = (IRepositoryLog<TEntity>)_unitOfWork.GetRepositoryByName(input.GetType().Name);
            if (repository == null)
                return; 
            await repository.AddAsync(input,token);
            await _unitOfWork.CompleteAsync(token);
        }

    }
}

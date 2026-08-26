using System.Threading.Tasks;
using CREDIT.Core.Repositories.Base;
using CREDIT.PersonalLoan.Application.Services.UseCases;
using CREDIT.Core.UnitOfWork;
using System.Threading;

namespace CREDIT.PersonalLoan.Application.Services
{
    public class LogService<TEntity> : ILogService<TEntity> where TEntity : class
    {
        private readonly IUnitOfWorkLog _unitOfWork;

        //private readonly IRepository<TEntity> repository;

        public LogService(IUnitOfWorkLog unitOfWork)
        {
            this._unitOfWork = unitOfWork;
            //this.repository = repository;
            //repository = (IRepository<TEntity>)unitOfWork.GetRepositoryByName(typeof(TEntity).Name);
        }
         
        public virtual async Task Create(TEntity input, CancellationToken token)
        {
            IRepositoryLog<TEntity> repository = (IRepositoryLog<TEntity>)_unitOfWork.GetRepositoryByName(input.GetType().Name);
            //var repository = (IRepository<TEntity>)value;
            await repository.AddAsync(input, token);

            await _unitOfWork.CompleteAsync(token);
        }

    }
}

//using CREDIT.Core.Repositories.Base;
//using CREDIT.Core.UnitOfWork;
//using NQDI.Admin.Application.BaseServices.Interfaces;
//using System.Threading;
//using System.Threading.Tasks;

//namespace NQDI.Admin.Application.BaseServices
//{
//	public class LogService<TEntity> : ILogService<TEntity> where TEntity : class
//	{
//		private readonly IUnitOfWorkLog unitOfWork; 
//		public LogService(IUnitOfWorkLog _unitOfWork)
//		{
//			unitOfWork = _unitOfWork;
			 
//		}
//		public virtual async Task Create(TEntity input, CancellationToken token)
//		{
//			IRepositoryLog<TEntity> repository = (IRepositoryLog<TEntity>)unitOfWork.GetRepositoryByName(input.GetType().Name);
//		 	await repository.AddAsync(input);
//			await unitOfWork.CompleteAsync();
//		}
//	}
//}

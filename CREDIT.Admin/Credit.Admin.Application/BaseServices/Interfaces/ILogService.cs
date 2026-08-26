using System.Threading.Tasks;

namespace NQDI.Admin.Application.BaseServices.Interfaces
{
	public interface ILogService<TEntity>
	{
		Task Create(TEntity input);
	}
}

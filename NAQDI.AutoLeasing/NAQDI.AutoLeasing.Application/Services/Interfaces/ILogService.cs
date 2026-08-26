using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.AutoLeasing.Application.Services.UseCases
{
    public interface ILogService<TEntity>
    {
        Task Create(TEntity input, CancellationToken token);
    }
}

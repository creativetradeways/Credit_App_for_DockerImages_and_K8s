using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Auth.Application.Services.UseCases
{
    public interface ILogService<TEntity>
    {
        Task Create(TEntity input, CancellationToken token);
    }
}

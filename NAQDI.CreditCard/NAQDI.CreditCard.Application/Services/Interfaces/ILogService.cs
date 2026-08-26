using System.Threading;
using System.Threading.Tasks;

namespace  CREDIT.CreditCard.Application.Services.UseCases
{
    public interface ILogService<TEntity>
    {
        Task Create(TEntity input, CancellationToken token);
    }
}

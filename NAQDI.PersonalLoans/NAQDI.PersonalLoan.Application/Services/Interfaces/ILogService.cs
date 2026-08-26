using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.PersonalLoan.Application.Services.UseCases
{
    public interface ILogService<TEntity>
    {
        Task Create(TEntity input, CancellationToken token);
    }
}

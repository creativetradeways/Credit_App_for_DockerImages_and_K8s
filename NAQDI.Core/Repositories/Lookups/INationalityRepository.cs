

using CREDIT.Core.Entities.Lookups;
using CREDIT.Core.Repositories.Base;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Core.Repositories.Lookups
{
    public interface INationalityRepository : IRepository<Nationality>
    {
        Task<Nationality > GetByCode(string code, CancellationToken token);
    }
}

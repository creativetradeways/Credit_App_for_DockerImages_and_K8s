using CREDIT.Core.Entities.Property;
using CREDIT.Core.Repositories.Base;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Core.Repositories.Akar
{
    public interface IAqarResponseRepository : IRepository<AqarResponse>
    {
        public Task<AqarResponse> GetByExternalId(string externalId, CancellationToken token);

    }
}

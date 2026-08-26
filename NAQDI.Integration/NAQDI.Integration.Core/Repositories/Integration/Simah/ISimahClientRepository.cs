using CREDIT.Integration.Core.Entities.Integeration.Simah;
using CREDIT.Integration.Core.Repositories.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Integration.Core.Repositories.Integration.Simah
{
    public interface ISimahClientRepository : IRepository<SimahClient>
    {
        Task<List<SimahClient>> GetAllClientSimahReportsByClientIdAsync(string clientId, CancellationToken token);
        Task<SimahClient> GetClientSimahReportByClientIdAsync(string clientId, CancellationToken token);
    }
}

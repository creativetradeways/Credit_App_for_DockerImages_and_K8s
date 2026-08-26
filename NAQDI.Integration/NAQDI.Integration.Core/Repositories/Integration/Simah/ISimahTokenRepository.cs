using CREDIT.Integration.Core.Entities.Integeration.Simah;
using CREDIT.Integration.Core.Entities.Integeration.Yakeen;
using CREDIT.Integration.Core.Repositories.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Integration.Core.Repositories.Integration.Simah
{
    public interface ISimahTokenRepository : IRepository<SimahToken>
    {
        Task<SimahToken> GetLastActive24HToken(  CancellationToken token);
    }
}

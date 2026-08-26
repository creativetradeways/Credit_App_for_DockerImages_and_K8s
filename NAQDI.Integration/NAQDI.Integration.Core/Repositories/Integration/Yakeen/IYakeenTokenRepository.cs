using CREDIT.Integration.Core.Entities.Integeration.Yakeen;
using CREDIT.Integration.Core.Repositories.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Integration.Core.Repositories.Integration.Yakeen
{
    public interface IYakeenTokenRepository : IRepository<YakeenToken>
    {
        Task<YakeenToken> GetLastActive24HToken( CancellationToken token);
    }
}

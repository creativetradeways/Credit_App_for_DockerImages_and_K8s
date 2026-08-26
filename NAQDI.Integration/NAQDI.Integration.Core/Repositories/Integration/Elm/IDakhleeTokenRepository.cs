using CREDIT.Integration.Core.Entities.Integeration.Elm;
using CREDIT.Integration.Core.Repositories.Base;

namespace CREDIT.Integration.Core.Repositories.Integration.Elm
{
    public interface IDakhleeTokenRepository : IRepository<DakhleeAccessToken>
    {
        Task<DakhleeAccessToken> GetLastActiveToken(CancellationToken token);
    }
}

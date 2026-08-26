using CREDIT.Core.Entities.Providers;
using CREDIT.Core.Repositories.Base;
using System.Threading.Tasks;
using System.Threading;
using System.Collections.Generic;
using CREDIT.Core.Dto;
using CREDIT.Core.Dto.NQDI.Provider;

namespace CREDIT.Core.Repositories.Providers
{
    public interface IProviderForbiddenCountriesRepository : IRepository<ProviderForbiddenCountry>
    {
        Task<List<ForbiddenCountryDTO>> GetProviderForbiddenCountries(
            int ProviderId,
            CancellationToken token);
    }
}
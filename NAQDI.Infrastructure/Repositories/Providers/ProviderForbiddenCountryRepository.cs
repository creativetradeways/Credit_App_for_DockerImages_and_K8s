using Microsoft.EntityFrameworkCore;
using CREDIT.Core;
using CREDIT.Core.Entities.Providers;
using CREDIT.Core.Global;
using CREDIT.Infrastructure.Data;
using CREDIT.Infrastructure.Repositories.Base;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq.Dynamic.Core;
using System.Linq;
using CREDIT.Core.Dto;
using CREDIT.Core.Entities.Lookups;
using CREDIT.Core.Dto.NQDI.Provider;
using System;
using CREDIT.Core.Repositories.Base;
using CREDIT.Core.Dto.IDto;
using System.Linq.Expressions;
using CREDIT.Core.Repositories.Providers;

namespace CREDIT.Infrastructure.Repositories.Providers
{

    public class ProviderForbiddenCountryRepository : Repository<ProviderForbiddenCountry>, IProviderForbiddenCountriesRepository
    {
        private readonly GlobalInfo _globalInfo;

        public ProviderForbiddenCountryRepository(NaqdiContext context, GlobalInfo globalInfo) : base(context)
        {            
            _globalInfo = globalInfo;
        }

        public async Task<List<ForbiddenCountryDTO>> GetProviderForbiddenCountries(int ProviderId, CancellationToken token)
        {
            var data = await (from c in Context.Country
                        from f in Context.ProviderForbiddenCountry.Where(x => x.CountryId == c.Id && x.ProviderId == ProviderId).DefaultIfEmpty()

                        select new ForbiddenCountryDTO
                        {
                            Id = c.Id,
                            Code = c.Code,
                            IsForbidden = f == null ? false : true,
                            iso_alpha2_code = c.iso_alpha2_code,
                            NameAr = c.NameAr,
                            NameEn = c.NameEn,
                            Nationalities = c.Nationalities
                        }).AsNoTracking().ToListAsync();

            return data;
        }
    }
}

using Credit.Admin.Application.Dto.Provider;
using Credit.Admin.Application.Dto.UserDataDto;
using CREDIT.Core.Dto.NQDI.Provider;
using CREDIT.Core.Entities.Lookups;
using CREDIT.Core.Entities.Providers;
using NQDI.Admin.Application.Dto;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Credit.Admin.Application.Services.Interfaces
{
    public interface IUserDataService
    {
        Task<UserMainDataDTO> GetUserDataByClientId(string clientId, CancellationToken token);
    }
}

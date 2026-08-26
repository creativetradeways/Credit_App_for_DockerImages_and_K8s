using Credit.Admin.Application.Dto.Provider;
using CREDIT.Core.Dto.NQDI.Provider;
using CREDIT.Core.Entities.Lookups;
using CREDIT.Core.Entities.Providers;
using NQDI.Admin.Application.Dto;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Credit.Admin.Application.Services.Interfaces
{
    public interface IProviderCommissionService
    {
        Task<PagingResultDto<ProviderCommissionDto>> GetAll(ProviderCommissionPagingInputDto pagingInputDto, CancellationToken token);
        Task<ProviderCommissionDto> ActivateDeactivate(long id, CancellationToken token);
        Task<ProviderCommissionDto> Update(ProviderCommissionDto providerCommissionDto, CancellationToken token);
        Task<bool> SaveData(ProviderCommissionDto pageInformations, CancellationToken token);
        Task<List<ProductType>> GetAllProductTypes(CancellationToken token);
        Task<List<CommissionType>> GetAllCommissionTypes(CancellationToken token);
        Task<List<ProviderCommissionDto>> GetProviderCommissionById(long providerId, CancellationToken token);
    }
}

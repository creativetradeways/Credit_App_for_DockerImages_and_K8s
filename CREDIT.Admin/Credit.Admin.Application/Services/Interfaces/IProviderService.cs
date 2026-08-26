using CREDIT.Core.Dto.NQDI.Provider;
using NQDI.Admin.Application.Dto;
using NQDI.Admin.Application.Dto.Notification;
using System.Threading;
using System.Threading.Tasks;

namespace NQDI.Admin.Application.Services.Interfaces
{
	public interface IProviderService
	{
		Task<PagingResultDto<ProviderDto>> GetAll(ProviderPagingInputDto pagingInputDto, CancellationToken token);
		Task<byte[]> ExportAll(ProviderPagingInputDto pagingInputDto, CancellationToken token);
		Task<ProviderDto> GetProviderById(long Id, CancellationToken token);
		Task<ProviderDto> ActivateDeactivate(long id, CancellationToken token);
        Task<ProviderDto> Save(ProviderDto providerDto, CancellationToken token); 
        Task<ProviderDto> Update(ProviderDto providerDto, CancellationToken token); 
    }
}

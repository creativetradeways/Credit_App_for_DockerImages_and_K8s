using NQDI.Admin.Application.Dto;
using NQDI.Admin.Application.Dto.Notification;
using System.Threading;
using System.Threading.Tasks;

namespace NQDI.Admin.Application.Services.Interfaces
{
	public interface IServiceProviderLogService
	{
		Task<PagingResultDto<ServiceProviderLogDto>> GetAll(ServiceProviderLogPagingInputDto pagingInputDto, CancellationToken token);
		Task<byte[]> ExportAll(ServiceProviderLogPagingInputDto pagingInputDto);
	}
}

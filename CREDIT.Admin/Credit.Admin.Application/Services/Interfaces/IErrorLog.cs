using NQDI.Admin.Application.Dto;
using NQDI.Admin.Application.Dto.Notification;
using System.Threading;
using System.Threading.Tasks;

namespace NQDI.Admin.Application.Services.Interfaces
{
	public interface IErrorLog
	{
		Task<PagingResultDto<ErrorLogDto>> GetAll(ErrorLogPagingInputDto pagingInputDto, CancellationToken token);
		Task<PagingResultDto<ErrorLogDto>> GetErrorCounts(ErrorLogPagingInputDto pagingInputDto, CancellationToken token);
		Task<byte[]> ExportAll(ErrorLogPagingInputDto pagingInputDto);
	}
}

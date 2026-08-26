
using Credit.Admin.Application.Dto.InvoiceDto;
using NQDI.Admin.Application.Dto;
using NQDI.Admin.Application.Dto.Notification;
using System.Threading;
using System.Threading.Tasks;

namespace NQDI.Admin.Application.Services.Interfaces
{
	public interface IInvoiceService
	{
		Task<PagingInvoiceResultDto<InvoiceDto>> GetAll(InvoicePagingInputDto pagingInputDto, CancellationToken token);
		Task<byte[]> ExportAll(InvoicePagingInputDto pagingInputDto, CancellationToken token);
		Task<bool> UpdateInvoiceStatus(UpdateInvoiceStatusDto request, CancellationToken token);

    }
}

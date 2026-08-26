using Credit.Admin.Application.Dto.FinanceDto;
using CREDIT.Auth.Core.Dto.User;
using CREDIT.Auth.Core.Entities.User;
using NQDI.Admin.Application.Dto;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace NQDI.Admin.Application.Services.Interfaces
{
	public interface IFinanceService
    {
        Task<IList<FinanceUserDto>> GetAllFinanceUsers(CancellationToken token);
        Task<bool> UpdateFinanceUserRole(UpdateFinanceUserRoleDto request, CancellationToken token);
        Task<FinanceUser> GetAllFinanceUsersByID(CancellationToken token);
        //Task<PagingInvoiceResultDto<InvoiceDto>> GetAll(InvoicePagingInputDto pagingInputDto, CancellationToken token);
        //Task<byte[]> ExportAll(InvoicePagingInputDto pagingInputDto);
    }
}

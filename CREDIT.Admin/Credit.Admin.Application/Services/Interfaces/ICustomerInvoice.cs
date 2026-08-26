using NQDI.Admin.Application.Dto;
using NQDI.Admin.Application.Dto.Notification;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Credit.Admin.Application.Services.Interfaces
{
    public interface ICustomerInvoice
    {
        Task<List<CustomerInvoiceDto>> GetAll(CancellationToken token);
    }
}

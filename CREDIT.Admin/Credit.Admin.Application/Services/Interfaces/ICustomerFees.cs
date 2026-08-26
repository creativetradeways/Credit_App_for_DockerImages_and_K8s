using Credit.Admin.Application.Dto.CustomerFeesDto;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Credit.Admin.Application.Services.Interfaces
{
    public interface ICustomerFees
    {
        Task<List<CustomerFeesDto>> GetAll(CancellationToken token);
        Task<bool> UpdateCustomerFees(CustomerFeesDto request, CancellationToken token);
    }
}

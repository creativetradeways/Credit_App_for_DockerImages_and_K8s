using NAQDI.Core.Entities.PropertyLoan.Approval;
using NAQDI.Core.Repositories.Base;

namespace NAQDI.Core.Repositories.PropertyLoan.Approval
{
    public interface IInvoiceRepository : IRepository<Invoice>
    {
        Invoice GetByRefIdAsync(string referenceId);
    }
}



using NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Approval;
using NAQDI.AutoLeasing.Core.Repositories.Base;

namespace NAQDI.AutoLeasing.Core.Repositories.AutoLeasing.Approval
{
    public interface IInvoiceRepository : IRepository<Invoice>
    {
        Invoice GetByRefIdAsync(string referenceId);
    }
}

using CREDIT.Core.Entities.Approval;
using CREDIT.Core.Repositories.Base;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Core.Repositories.Approval
{
    public interface IInvoiceRepository : IRepository<Invoice>
    {
        Task<Invoice> GetByRefIdAsync(string referenceId, CancellationToken token);
    }
}

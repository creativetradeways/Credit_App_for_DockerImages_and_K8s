using NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Approval;
using NAQDI.AutoLeasing.Core.Repositories.Base;

namespace NAQDI.AutoLeasing.Core.Repositories.AutoLeasing.Approval
{
    public interface IAgreementRepository : IRepository<Agreement>
    {
        Agreement GetByRefIdAsync(string referenceId);
    }
}

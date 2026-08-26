using CREDIT.Core.Entities.Approval;
using CREDIT.Core.Entities.Dto;
using CREDIT.Core.Repositories.Base;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Core.Repositories.Approval
{
    public interface IAgreementRepository : IRepository<Agreement>
    {
        Task<Agreement > GetByRefIdAsync(string referenceId, CancellationToken token);
        Task<ContractDTO> GetContractByRefId(string referenceId, CancellationToken token);
        Task<List<ContractDTO>> GetContractsByProvider(int? providerId, CancellationToken token);
    }
}

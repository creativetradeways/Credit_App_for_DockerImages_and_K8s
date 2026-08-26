using NAQDI.AutoLeasing.Core.Repositories.Base;
using System.Threading.Tasks;
using NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Funding;

namespace NAQDI.AutoLeasing.Core.Repositories.AutoLeasing.Funding
{
    public interface IFundingRequestAttachmentRepository : IRepository<FundingRequestAttachment>
    {
        Task<FundingRequestAttachment> GetFirstOrDefault();
    }

}

using CREDIT.Auth.Core.Entities.Complains;
using CREDIT.Auth.Core.Repositories.Base;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Auth.Core.Repositories.Complain
{
    public interface IComplainCommentRepository : IRepository<ComplainComment>
    {
        Task<IList<ComplainComment>> GetAllComplainComment(long complainID, CancellationToken token);
    }


}

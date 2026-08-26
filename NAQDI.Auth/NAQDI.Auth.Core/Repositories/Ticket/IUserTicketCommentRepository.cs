using CREDIT.Auth.Core.Entities.Tickets;
using CREDIT.Auth.Core.Repositories.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Auth.Core.Repositories.Ticket
{
    public interface IUserTicketCommentRepository : IRepository<UserTicketComment>
    {
        Task<IList<UserTicketComment>> GetAllUserTicketComment(long ticketID, CancellationToken token);
    }


}

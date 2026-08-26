using CREDIT.Auth.Core.Entities.Tickets;
using CREDIT.Auth.Core.Global;
using CREDIT.Auth.Core.Repositories.Ticket;
using CREDIT.Auth.Infrastructure.Data;
using CREDIT.Auth.Infrastructure.Repositories.Base;
using CREDIT.Core.Entities.Users;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Auth.Infrastructure.Repositories.Ticket
{
    public class UserTicketCommentRepository : Repository<UserTicketComment>, IUserTicketCommentRepository
    {
        private readonly DbSet<UserTicketComment> _dbSet;
        private readonly GlobalInfo _globalInfo;

        public UserTicketCommentRepository(NAQDIAuthContext econtext, GlobalInfo globalInfo) : base(econtext)
        {
            _dbSet = context.Set<UserTicketComment>();
            this._globalInfo = globalInfo;
        }

        public async Task<IList<UserTicketComment>> GetAllUserTicketComment(long ticketID, CancellationToken token) 
        {


            var userTiketComment = context.UserTicketComment.Where(x => x.TicketId == ticketID);

            if (userTiketComment.Any())
                return await userTiketComment.ToListAsync(token);
            else
                return null;


        }
    }
}

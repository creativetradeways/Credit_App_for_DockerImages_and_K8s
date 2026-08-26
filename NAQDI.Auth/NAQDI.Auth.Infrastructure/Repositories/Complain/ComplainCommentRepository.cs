using CREDIT.Auth.Core.Entities.Complains;
using CREDIT.Auth.Core.Entities.Tickets;
using CREDIT.Auth.Core.Global;
using CREDIT.Auth.Core.Repositories.Complain;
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

namespace CREDIT.Auth.Infrastructure.Repositories.Complain
{
    public class ComplainCommentRepository : Repository<ComplainComment>, IComplainCommentRepository
    {
        private readonly DbSet<ComplainComment> _dbSet;
        private readonly GlobalInfo _globalInfo;

        public ComplainCommentRepository(NAQDIAuthContext econtext, GlobalInfo globalInfo) : base(econtext)
        {
            _dbSet = context.Set<ComplainComment>();
            this._globalInfo = globalInfo;
        }

        public async Task<IList<ComplainComment>> GetAllComplainComment(long complainID, CancellationToken token)
        {
            var complainComment = context.ComplainComment.Where(x => x.ComplainId == complainID);
            if (complainComment.Any())
                return await complainComment.ToListAsync(token);
            else
                return null;
        }
    }
}

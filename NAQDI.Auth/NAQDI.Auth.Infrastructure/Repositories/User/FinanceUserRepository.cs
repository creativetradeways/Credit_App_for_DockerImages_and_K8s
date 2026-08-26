using CREDIT.Auth.Core.Dto.User;
using CREDIT.Auth.Core.Entities.User;
using CREDIT.Auth.Core.Global;
using CREDIT.Auth.Core.Repositories.User;
using CREDIT.Auth.Infrastructure.Data;
using CREDIT.Auth.Infrastructure.Repositories.Base;
using CREDIT.Core.Entities.Users;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Auth.Infrastructure.Repositories.User
{
    public class FinanceUserRepository : Repository<FinanceUser>, IFinanceUserRepository
    {
        private readonly DbSet<FinanceUser> _dbSet;
        private readonly GlobalInfo _globalInfo;
     

        public FinanceUserRepository(NAQDIAuthContext econtext, GlobalInfo globalInfo) : base(econtext)
        {
            _dbSet = context.Set<FinanceUser>();
            this._globalInfo = globalInfo;
        }
        public async Task<IList<FinanceUserDto>> GetAllFinanceUser(CancellationToken token)
        {
            List<FinanceUserDto> result = new List<FinanceUserDto>();
            var query = BuildApprovementQueueQuery();
            var data = await query.ToListAsync(token);
            foreach (var item in data)
            {
                FinanceUserDto dto = new FinanceUserDto
                {
                    Id = item.Id,
                    UserName = item.UserName,
                    PhoneNumber = item.PhoneNumber,
                    FinanceUserRole = item.Role
                };
                result.Add(dto);
            }


            return result;

        }
        public async Task<FinanceUser> GetFinanceUserByID(string id, CancellationToken token)
        {
            return await context.FinanceUser.FirstOrDefaultAsync(item=>item.UserId== id, token);
        }
        private IQueryable<dynamic> BuildApprovementQueueQuery(int? providerId = null, string referenceId = null)
        {
            var query = from q in context.FinanceUser

                        join u in context.Users on q.UserId equals u.Id

                        select new
                        {
                            Id = u.Id ?? null,
                            UserName = u.UserName ?? null,
                            PhoneNumber = u.PhoneNumber ?? null,
                            Role = q.FinanceUserRole

                        };

            return query.Distinct();
        }
    }
}

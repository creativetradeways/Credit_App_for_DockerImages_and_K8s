using CREDIT.Core.Dto.Integraion.Email;
using CREDIT.Core.Dto.NQDI;
using CREDIT.Core.Entities.Notifications;
using CREDIT.Core.Repositories.Integration;
using CREDIT.Infrastructure.Data;
using CREDIT.Infrastructure.Repositories.Base;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;

namespace CREDIT.Infrastructure.Repositories.Integration
{
    public class EmailNotificationRepository : Repository<EmailNotification>, IEmailNotificationRepository
    {
        private readonly DbSet<EmailNotification> dbSet;
        public EmailNotificationRepository(NaqdiContext _econtext) : base(_econtext)
        {
            dbSet = Context.Set<EmailNotification>();
        }
        public async Task<ICollection<EmailNotification>> GetAll(EmailNotificationPagingInputDto pagingInputDto)
        {
            var query = dbSet.AsQueryable();
            //query = query.Where(u => u.ProductTypeId == Convert.ToInt32(GlobalInfo.productTypeId));
            if (pagingInputDto.email != null)
            {
                query = query.Where(u => u.Email == pagingInputDto.email);
            }
            if (pagingInputDto.memberId != null)
            {
                query = query.Where(u => u.ClientId == pagingInputDto.memberId);
            }

            return await query.ToListAsync();
        }
        public async Task<Tuple<ICollection<EmailNotification>, int>> GetAllAsync(PagingInput pagingInputDto)
        {
            var query = dbSet.AsQueryable();
            if (pagingInputDto.HiddenFilter != null)
            {
                query = query.Where(pagingInputDto.HiddenFilter);
            }
            if (pagingInputDto.Filter != null)
            {
                var props = typeof(EmailNotification).GetProperties()
                    .Where(prop => Attribute.IsDefined(prop, typeof(Attribute)));
                var condition = "";
                foreach (var p in props)
                {
                    condition = (condition == "" ? condition : condition + " || ") + p.Name + ".Contains(@0)";
                }
                query = query.Where(condition, pagingInputDto.Filter);
            }
            var order = query.OrderBy(pagingInputDto.OrderByField + " " + pagingInputDto.OrderType);
            var page = order.Skip(pagingInputDto.PageNumber * pagingInputDto.PageSize - pagingInputDto.PageSize).Take(pagingInputDto.PageSize);
            var total = await query.CountAsync();
            return new Tuple<ICollection<EmailNotification>, int>(await page.ToListAsync(), total);
        }
    }
}

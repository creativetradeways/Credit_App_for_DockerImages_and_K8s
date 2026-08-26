using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using CREDIT.Auth.Core.Dto.IDto;
using CREDIT.Auth.Core.Dto.IDto.Notification;
using CREDIT.Auth.Core.Global;
using CREDIT.Auth.Core.Repositories.Notification;
using CREDIT.Auth.Infrastructure.Data;
using CREDIT.Auth.Infrastructure.Repositories.Base;

namespace CREDIT.Auth.Infrastructure.Repositories.Integration.Notification
{
    public class NotificationRepository : Repository<Core.Entities.Integeration.Notification.Notification>, INotificationRepository
    {
        private readonly DbSet<Core.Entities.Integeration.Notification.Notification> dbSet;
        private readonly GlobalInfo globalInfo;

        public NotificationRepository(NAQDIAuthContext _econtext, GlobalInfo globalInfo) : base(_econtext)
        {
            dbSet = context.Set<Core.Entities.Integeration.Notification.Notification>();
            this.globalInfo = globalInfo;
        }

        public async Task<PagingNotificationResultDto<Core.Entities.Integeration.Notification.Notification>> GetAllAsync(INotificationPagingInputDto pagingInputDto, CancellationToken token)
        {
            PagingNotificationResultDto<Core.Entities.Integeration.Notification.Notification> result = new PagingNotificationResultDto<Core.Entities.Integeration.Notification.Notification>();
            var query = dbSet.OrderByDescending(x=>x.CreateDate).AsQueryable();
            query = query.Where(x => x.UserId == globalInfo.UserId && x.IsNafath == false  );
            var  notificationDto = await query.ToListAsync(token);
            result.Total = notificationDto.Count; 
            result.Result = notificationDto.Skip(pagingInputDto.PageNumber * pagingInputDto.PageSize - pagingInputDto.PageSize).Take(pagingInputDto.PageSize).ToList();
            return result; 
        }

        public async Task<ICollection<Core.Entities.Integeration.Notification.Notification>> GetAllNotRead(  CancellationToken token)
        {
            var userNotifications = await dbSet.Where(n => !n.IsRead && n.UserId == globalInfo.UserId).ToListAsync(token);
            return userNotifications;
        }
        public async Task<Core.Entities.Integeration.Notification.Notification[]> GetAllPenddingAsync(  CancellationToken token)
        {

            var query = dbSet.AsQueryable();

            query = query.Where(x => x.UserId == globalInfo.UserId && x.IsPendding);

            var order = query.OrderBy("CreateDate" + " " + "Desc");
            var total = await query.CountAsync(token);


            return await order.ToArrayAsync(token);
        }
    }
}

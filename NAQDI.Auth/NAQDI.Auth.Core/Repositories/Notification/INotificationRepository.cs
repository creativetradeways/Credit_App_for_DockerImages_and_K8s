using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Auth.Core.Dto.IDto;
using CREDIT.Auth.Core.Dto.IDto.Notification;
using CREDIT.Auth.Core.Repositories.Base;

namespace CREDIT.Auth.Core.Repositories.Notification
{
    public interface INotificationRepository : IRepository<Entities.Integeration.Notification.Notification>
    {
        Task<PagingNotificationResultDto<Core.Entities.Integeration.Notification.Notification>> GetAllAsync(INotificationPagingInputDto notificationPagingInputDto, CancellationToken token);

        Task<Entities.Integeration.Notification.Notification[]> GetAllPenddingAsync(  CancellationToken token);
        Task<ICollection<Entities.Integeration.Notification.Notification>> GetAllNotRead(  CancellationToken token);

    }
}


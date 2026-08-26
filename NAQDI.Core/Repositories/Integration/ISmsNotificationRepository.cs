using CREDIT.Core.Dto.Integraion.SMS;
using CREDIT.Core.Dto.NQDI;
using CREDIT.Core.Entities.Notifications;
using CREDIT.Core.Repositories.Base;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CREDIT.Core.Repositories.Integration
{
    public interface ISmsNotificationRepository : IRepository<SmsNotification>
    { 
        Task<ICollection<SmsNotification>> GetAll(SmsNotificationPagingInputDto pagingInputDto);
        Task<Tuple<ICollection<SmsNotification>, int>> GetAllAsync(PagingInput pagingInputDto);
    }
}

using CREDIT.Core.Dto.Integraion.Email;
using CREDIT.Core.Entities.Notifications;
using CREDIT.Core.Repositories.Base;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CREDIT.Core.Repositories.Integration
{
    public interface IEmailNotificationRepository : IRepository<EmailNotification>
    { 
        Task<ICollection<EmailNotification>> GetAll(EmailNotificationPagingInputDto pagingInputDto);
    }
}

using NQDI.Admin.Application.Dto;
using NQDI.Admin.Application.Dto.Notification;
using NQDI.Admin.Core.IDto.Notification;
using System.Threading;
using System.Threading.Tasks;

namespace NQDI.Admin.Application.Services.Interfaces
{
    public interface IEmailNotificationService
    {
        Task<PagingNotificationResultDto<EmailNotificationDto>> GetAll(EmailNotificationPagingInputDto notificationPagingInputDto, CancellationToken token);
        Task<byte[]> ExportAll(EmailNotificationPagingInputDto pagingInputDto, CancellationToken token);
    }
}

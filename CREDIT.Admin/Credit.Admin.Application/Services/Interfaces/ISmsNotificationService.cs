using NQDI.Admin.Application.Dto;
using NQDI.Admin.Application.Dto.Notification;
using NQDI.Admin.Core.IDto.Notification;
using System.Threading;
using System.Threading.Tasks;

namespace NQDI.Admin.Application.Services.Interfaces
{
    public interface ISmsNotificationService
    {
        Task<PagingNotificationResultDto<SmsNotificationDto>> GetAll(SmsNotificationPagingInputDto dto, CancellationToken token);
        Task<byte[]> ExportAll(SmsNotificationPagingInputDto dto, CancellationToken token);
    }
}

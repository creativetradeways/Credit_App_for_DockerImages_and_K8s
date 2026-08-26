using NQDI.Admin.Application.Dto;
using NQDI.Admin.Application.Dto.Notification;
using NQDI.Admin.Application.Enums;
using NQDI.Admin.Core.IDto.Notification;
using System.Threading;
using System.Threading.Tasks;

namespace NQDI.Admin.Application.Services.Interfaces
{
	public interface INotificationService
	{
		Task<PagingNotificationResultDto<NotificationDto>> GetAll(NotificationPagingInputDto notificationPagingInputDto, CancellationToken token);
		Task<NotificationDto[]> GetAllPendding();
		Task SetAsRead(long notificationId);
		Task SetAllAsRead();
		Task SentToUser(string message, string userId, NotificationTypeEnum notificationType, string infoId = "", string infoDesc = "");
		Task SentToUsers(string message, string[] userId, NotificationTypeEnum notificationType, string infoId = "", string infoDesc = "");
		//Task SentToPermission(string message, string permission, NotificationTypeEnum notificationType, string infoId = "", string infoDesc = "");
	}
}

using NQDI.Admin.Core.IDto.Notification;
using System.Threading.Tasks;

namespace NQDI.Admin.Application.Services.Interfaces
{
	public interface INotification
	{
		Task<bool> Send(NotificationDto notificationDto);
	}
}

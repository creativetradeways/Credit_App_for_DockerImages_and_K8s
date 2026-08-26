//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;
//using NQDI.Admin.API.Filters;
//using NQDI.Admin.Application.Dto;
//using NQDI.Admin.Application.Dto.Notification;
//using NQDI.Admin.Application.Services.Interfaces;
//using NQDI.Admin.Core.IDto.Notification;
//using System.Threading;
//using System.Threading.Tasks;

//namespace NQDI.Admin.API.Controllers
//{
//	[Route("api/[controller]")]
//	[ApiController]
//	[AppAuthorize]
//	public class NotificationController : ControllerBase
//	{
//		private readonly INotificationService service;
//		private readonly INotification notification;
//		public NotificationController(INotificationService service, INotification notification)
//		{
//			this.service = service;
//			this.notification = notification;
//		}
//		[HttpGet]
//		[ProducesResponseType(StatusCodes.Status200OK)]
//		[Route("[action]")]
//		public async Task<PagingNotificationResultDto<NotificationDto>> GetAll([FromQuery] NotificationPagingInputDto notificationPagingInputDto, CancellationToken token)
//		{
//			return await service.GetAll(notificationPagingInputDto, token);
//		}
//		[HttpGet]
//		[ProducesResponseType(StatusCodes.Status200OK)]
//		[Route("[action]")]
//		public async Task<NotificationDto[]> GetAllPendding(CancellationToken token)
//		{
//			return await service.GetAllPendding(token);
//		}
		 
//		[HttpPost]
//		[ProducesResponseType(StatusCodes.Status200OK)]
//		[Route("[action]")]
//		public async Task SetAllAsRead(CancellationToken token)
//		{
//			await service.SetAllAsRead(token);
//		}
//		[HttpPost]
//		[ProducesResponseType(StatusCodes.Status200OK)]
//		[Route("[action]")]
//		public async Task SetAsRead(long notificationId, CancellationToken token)
//		{
//			await service.SetAsRead(notificationId, token);
//		}
//	}
//}

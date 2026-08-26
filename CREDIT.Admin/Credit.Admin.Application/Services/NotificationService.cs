//using CREDIT.Core.UnitOfWork;
//using NQDI.Admin.Application.Dto;
//using NQDI.Admin.Application.Dto.Notification;
//using NQDI.Admin.Application.Enums;
//using NQDI.Admin.Application.Services.Interfaces;
//using NQDI.Admin.Core.IDto.Notification;
//using System.Collections.Generic;
//using System.Linq;
//using System.Threading;
//using System.Threading.Tasks;

//namespace NQDI.Admin.Application.Services
//{
//    public class NotificationService : INotificationService
//	{
//		private readonly IUnitOfWork unitOfWork;
//		private readonly INotification notification;
//		private readonly IUserService userService;
//		private readonly IMailSender mailSender;
//		public NotificationService(IUnitOfWork unitOfWork
//			, INotification notification
//			, IUserService userService
//			, IMailSender mailSender
//			)
//		{
//			this.unitOfWork = unitOfWork;
//			this.notification = notification;
//			this.userService = userService;
//			this.mailSender = mailSender;
//		}
//		public async Task SetAllAsRead(CancellationToken token)
//		{
//			var userNotifications = await unitOfWork.Notification.GetAllNotRead();
//			foreach (var userNotification in userNotifications)
//			{
//				userNotification.IsRead = true;
//			}
//			await unitOfWork.CompleteAsync(token);
//		}
//		public async Task SetAsRead(long notificationId, CancellationToken token)
//		{
//			var entity = await unitOfWork.Notification.GetByIdAsync(notificationId);
//			entity.IsRead = true;
//			await unitOfWork.CompleteAsync(token);
//		}
//		public async Task SentToUser(string message, string userId, NotificationTypeEnum notificationType, string infoId, string infoDesc, CancellationToken token)
//		{
//			NotificationDto notificationDto = new NotificationDto()
//			{
//				IsRead = false,
//				Message = message,
//				UserId = userId,
//				NotificationType = notificationType,
//				InfoDesc = infoDesc,
//				InfoId = infoId
//			};
//			var entity = Mapper.MapperObject.Mapper.Map<NQDI.Dashboard.Core.Entities.Auth.Notification>(notificationDto);
//			entity.IsPendding = true;
//			await unitOfWork.Notification.AddAsync(entity);
//			await unitOfWork.CompleteAsync(token);
//			notificationDto.Id = entity.Id;
//			notificationDto.CreateDate = entity.CreateDate;
//			var IsSent = await notification.Send(notificationDto);
//			await mailSender.SendMailAsync(userId, message, infoDesc);
//			if (IsSent)
//			{
//				entity.IsPendding = false;
//				await unitOfWork.CompleteAsync(token);
//			}
//		}
//		public async Task SentToUsers(string message, string[] usersIds, NotificationTypeEnum notificationType, string infoId, string infoDesc, CancellationToken token)
//		{
//			foreach (var user in usersIds)
//			{
//				NotificationDto notificationDto = new NotificationDto()
//				{
//					IsRead = false,
//					Message = message,
//					UserId = user,
//					NotificationType = notificationType,
//					InfoDesc = infoDesc,
//					InfoId = infoId,
//				};
//				var entity = Mapper.MapperObject.Mapper.Map<NQDI.Dashboard.Core.Entities.Auth.Notification>(notificationDto);
//				entity.IsPendding = true;
//				await unitOfWork.Notification.AddAsync(entity);
//				await unitOfWork.CompleteAsync(token);
//				notificationDto.Id = entity.Id;
//				notificationDto.CreateDate = entity.CreateDate;
//				var IsSent = await notification.Send(notificationDto);
//				await mailSender.SendMailAsync(user, message, infoDesc);
//				if (IsSent)
//				{
//					entity.IsPendding = false;
//				}
//			};
//			await unitOfWork.CompleteAsync(token);
//		}
//		//public async Task SentToPermission(string message, string permission, NotificationTypeEnum notificationType, string infoId, string infoDesc)
//		//{
//		//	var users = await userService.GetUsersPermission(permission);
//		//	var usersId = users.Select(x => x.Id).ToArray();
//		//	await SentToUsers(message, usersId, notificationType, infoId, infoDesc);
//		//}
//		public async Task<PagingNotificationResultDto<NotificationDto>> GetAll(NotificationPagingInputDto notificationPagingInputDto, CancellationToken token)
//		{
//			var result = await unitOfWork.Notification.GetAllAsync(notificationPagingInputDto);
//			var list = Mapper.MapperObject.Mapper
//				.Map<IList<NotificationDto>>(result.Item1);
//			var response = new PagingNotificationResultDto<NotificationDto>
//			{
//				Result = list,
//				TotalUnRead = result.Item2,
//				Total = result.Item2
//			};
//			return response;
//		}
//		public async Task<NotificationDto[]> GetAllPendding(CancellationToken token)
//		{
//			List<Notification>  result = await unitOfWork.Notification.GetAllPenddingAsync();
//			foreach (var item in result)
//			{
//				item.IsPendding = false;
//			}
//			await unitOfWork.CompleteAsync(token);
//			var response = Mapper.MapperObject.Mapper
//				.Map<NotificationDto[]>(result);
//			return response;
//		}
//	}
//}
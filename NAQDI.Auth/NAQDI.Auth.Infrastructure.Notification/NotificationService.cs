using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using CREDIT.Auth.Core.Dto.IDto;
using CREDIT.Auth.Core.Dto.IDto.Notification;
using CREDIT.Auth.Core.Entities.Integeration.Notification;
using CREDIT.Auth.Core.Helpers;
using CREDIT.Auth.Core.UnitOfWork; 
using AutoMapper;

namespace CREDIT.Auth.Infrastructure.Notification
{
    //public class NotificationService : INotificationService
    //{
    //    private readonly IUnitOfWork _unitOfWork;
    //    private readonly INotificationContext _notification;
    //    private readonly IServiceScopeFactory _serviceScopeFactory;

    //    public NotificationService(IUnitOfWork unitOfWork
    //        , INotificationContext notification
    //        , IServiceScopeFactory serviceScopeFactory
    //        )
    //    {
    //        this._unitOfWork = unitOfWork;
    //        this._notification = notification;
    //        _serviceScopeFactory = serviceScopeFactory;
    //    }

    //    public async Task SetAllAsRead(CancellationToken token)
    //    {
    //        var userNotifications = await _unitOfWork.Notification.GetAllNotRead(token);
    //        foreach (var userNotification in userNotifications)
    //        {
    //            userNotification.IsRead = true;
    //        }
    //        await _unitOfWork.CompleteAsync(token);
    //    }
    //    public async Task SetAsRead(long notificationId, CancellationToken token)
    //    {
    //        var entity = await _unitOfWork.Notification.GetByIdAsync(notificationId , token);
    //        entity.IsRead = true;
    //        await _unitOfWork.CompleteAsync(token);
    //    }
    //    public async Task SetAsCompleted(long notificationId , CancellationToken token)
    //    {
    //        var entity = await _unitOfWork.Notification.GetByIdAsync(notificationId,token);
    //        entity.Completed = true;
    //        await _unitOfWork.CompleteAsync(token);
    //    }

    //    public async Task SentToUser(string message_ar, string message_en , string userId,  int type ,CancellationToken token, string? infoId, string? infoDesc)
    //    {
    //        NotificationDto notificationDto = new NotificationDto()
    //        {
    //            IsRead = false,
    //            Message_Ar = message_ar,
    //            Message_En = message_en,
    //            UserId = userId,
    //            InfoDesc = infoDesc,
    //            InfoId = infoId,
    //            IsNafath =false,
    //            Type = type
    //        };
    //        var entity = Mapper.MapperObject.Mapper.Map<CREDIT.Auth.Core.Entities.Integeration.Notification.Notification>(notificationDto);
    //        entity.IsPendding = true;
    //        await _unitOfWork.Notification.AddAsync(entity, token);
    //        await _unitOfWork.CompleteAsync(token);
    //        notificationDto.Id = entity.Id;
    //        notificationDto.CreateDate = entity.CreateDate;
    //        await _notification.Send(notificationDto, "UserMessages");           
    //    }
    //    public async Task SentNafathToUser(string message , string userId, CancellationToken token, string? infoId, string? infoDesc)
    //    {
    //        using (var scope = _serviceScopeFactory.CreateScope())
    //        {
    //            var _uof = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
    //            NotificationDto notificationDto = new NotificationDto()
    //            {
    //                IsRead = false,
    //                Message_Ar = message,
    //                Message_En = message,
    //                UserId = userId,
    //                IsNafath = true
    //            };
    //            var entity = Mapper.MapperObject.Mapper.Map<CREDIT.Auth.Core.Entities.Integeration.Notification.Notification>(notificationDto);
    //            entity.IsPendding = true;
    //            await _uof.Notification.AddAsync(entity,token);
    //            await _uof.CompleteAsync(token);
    //            notificationDto.Id = entity.Id;
    //            notificationDto.CreateDate = entity.CreateDate;
    //            var isSent = await _notification.Send(notificationDto, "UserMessages");//NafathMessage
    //            if (isSent)
    //            {
    //                entity.IsPendding = false;
    //                await _uof.CompleteAsync(token);
    //            }
    //        }
    //    }
    //    public async Task SentToUsers(string message_ar, string message_en, string[] usersIds, CancellationToken token, string? infoId, string? infoDesc)
    //    {
    //        foreach (var user in usersIds)
    //        {
    //            NotificationDto notificationDto = new NotificationDto()
    //            {
    //                IsRead = false,
    //                Message_Ar   = message_ar,
    //                Message_En = message_en,    
    //                UserId = user,
    //                InfoDesc = infoDesc,
    //                InfoId = infoId,
    //                IsNafath = false
    //            };
    //            var entity = Mapper.MapperObject.Mapper.Map<CREDIT.Auth.Core.Entities.Integeration.Notification.Notification>(notificationDto);
    //            entity.IsPendding = true;
    //            await _unitOfWork.Notification.AddAsync(entity, token);
    //            await _unitOfWork.CompleteAsync(token);
    //            notificationDto.Id = entity.Id;
    //            notificationDto.CreateDate = entity.CreateDate;
    //            var isSent = await _notification.Send(notificationDto, "UserMessages");
    //            //await mailSender.SendMailAsync(user, message, infoDesc);
    //            if (isSent)
    //            {
    //                entity.IsPendding = false;

    //            }
    //        };
    //        await _unitOfWork.CompleteAsync(token);
    //    }
    //    public async Task<PagingNotificationResultDto<NotificationDto>> GetAll(NotificationPagingInputDto notificationPagingInputDto, CancellationToken token)
    //    {
    //        var result = await _unitOfWork.Notification.GetAllAsync(notificationPagingInputDto, token);
    //        var list = Mapper.MapperObject.Mapper.Map<IList<NotificationDto>>(result.Result);

    //        var response = new PagingNotificationResultDto<NotificationDto>
    //        {
    //            Result = list, 
    //            Total = result.Total,
    //        };
    //        return response;
    //    }
    //    public async Task<NotificationDto[]> GetAllPendding(CancellationToken token)
    //    {
    //        var result = await _unitOfWork.Notification.GetAllPenddingAsync(token);
    //        foreach (var item in result)
    //        {
    //            item.IsPendding = false;

    //        }
    //        await _unitOfWork.CompleteAsync(token);
    //        var response = Mapper.MapperObject.Mapper
    //            .Map<NotificationDto[]>(result);

    //        return response;
    //    }
    //}
}
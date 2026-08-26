using System.Collections.Generic;
using System.Threading.Tasks;
using CREDIT.Auth.Core.Helpers;
using CREDIT.Core.Entities.Notifications;
using CREDIT.Core.Helpers;
using CREDIT.Core.Notifications;
using CREDIT.PropertyLoan.Application.Services.UseCases;
using CREDIT.Core.UnitOfWork;

namespace CREDIT.PropertyLoan.Application.Services.UseCases
{
    //public class NotificationService :INotificationService
    //{
    //    private readonly IUnitOfWork _unitOfWork;
    //    private readonly INotificationContext _notification;
    //    private readonly IEmailNotification _mailSender;

    //    public NotificationService(IUnitOfWork unitOfWork
    //        ,INotificationContext notification 
    //        ,IEmailNotification mailSender
    //        ) 
    //    {
    //        this._unitOfWork = unitOfWork;
    //        this._notification = notification;
    //        this._mailSender = mailSender;
    //    }

    //    public async Task SetAllAsRead()
    //    {
    //        var userNotifications = await _unitOfWork.Notification.GetAllNotRead();
    //        foreach(var userNotification in userNotifications)
    //        {
    //           userNotification.IsRead=true;
    //        }
    //        await _unitOfWork.CompleteAsync(token);
    //    }
    //    public async Task SetAsRead(long notificationId)
    //    {  
    //      var entity = await _unitOfWork.Notification.GetByIdAsync(notificationId);
    //      entity.IsRead = true;
    //      await _unitOfWork.CompleteAsync(token);
    //    }
    //    public async Task SentToUser(string message,string userId ,string ?infoId, string ?infoDesc)
    //    {
    //        GetNotificationOutput notificationDto = new GetNotificationOutput()
    //        {
    //            IsRead = false,
    //            Message = message,
    //            UserId = userId,
    //            InfoDesc = infoDesc,
    //            InfoId = infoId
    //        };
    //        var entity=Mapper.MapperObject.Mapper.Map<Notification>(notificationDto);
    //        entity.IsPendding=true;
    //        await _unitOfWork.Notification.AddAsync(entity);
    //        await _unitOfWork.CompleteAsync(token);
    //        notificationDto.Id = entity.Id;
    //        notificationDto.CreateDate = entity.CreateDate;
    //        var isSent = await _notification.Send(notificationDto);
    //       // await mailSender.SendMailAsync(userId,message,infoDesc);
    //        if (isSent)
    //        {
    //            entity.IsPendding = false;
    //            await _unitOfWork.CompleteAsync(token);
    //        }
    //    }
    //    public async Task SentToUsers(string message, string[] usersIds, string ?infoId, string? infoDesc)
    //    {
    //        foreach(var user in usersIds)
    //        {
    //            GetNotificationOutput notificationDto = new GetNotificationOutput()
    //            {
    //                IsRead = false,
    //                Message = message,
    //                UserId = user,
    //                InfoDesc = infoDesc,
    //                InfoId=infoId,
    //            };
    //            var entity = Mapper.MapperObject.Mapper.Map<Notification>(notificationDto);
    //            entity.IsPendding = true;
    //            await _unitOfWork.Notification.AddAsync(entity);
    //            await _unitOfWork.CompleteAsync(token);
    //            notificationDto.Id = entity.Id;
    //            notificationDto.CreateDate= entity.CreateDate;
    //            var isSent = await _notification.Send(notificationDto);
    //            //await mailSender.SendMailAsync(user, message, infoDesc);
    //            if (isSent)
    //            {
    //                entity.IsPendding = false;

    //            }
    //        };
    //        await _unitOfWork.CompleteAsync(token);
    //    }
    //    public async Task<PagingNotificationOutput<GetNotificationOutput>> GetAll(NotificationPagingInput notificationPagingInputDto)
    //    {
    //        var result = await _unitOfWork.Notification.GetAllAsync(notificationPagingInputDto);
    //        var list = Mapper.MapperObject.Mapper
    //            .Map<IList<GetNotificationOutput>>(result.Item1);

    //        var response = new PagingNotificationOutput<GetNotificationOutput>
    //        {
    //            Result = list,
    //            TotalUnRead=result.Item3,
    //            Total = result.Item2
    //        };

    //        return response;
    //    }
    //    public async Task<GetNotificationOutput[]> GetAllPendding()
    //    {
    //        var result = await _unitOfWork.Notification.GetAllPenddingAsync();
    //        foreach (var item in result)
    //        {
    //            item.IsPendding = false;

    //        }
    //        await _unitOfWork.CompleteAsync(token);
    //        var response = Mapper.MapperObject.Mapper
    //            .Map<GetNotificationOutput[]>(result);

    //        return response;
    //    }
    //}
}
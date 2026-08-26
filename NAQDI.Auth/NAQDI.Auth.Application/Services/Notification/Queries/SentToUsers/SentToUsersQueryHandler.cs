using MediatR;
using CREDIT.Auth.Core.Dto.IDto.Notification;
using CREDIT.Auth.Core.UnitOfWork;
using CREDIT.Auth.Infrastructure.Notification;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Auth.Application.Services.Ticket.Queries.SentToUsers
{


    public class SentToUsersQueryHandler : IRequestHandler<SentToUsersQuery >
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly INotificationContext _notification;
        public SentToUsersQueryHandler(IUnitOfWork unitOfWork, INotificationContext notification)
        {
            _unitOfWork = unitOfWork;
            _notification = notification;   
        }

        public async Task Handle(SentToUsersQuery request, CancellationToken token)
        {
            foreach (var user in request.userId)
            {
                NotificationDto notificationDto = new NotificationDto()
                {
                    IsRead = false,
                    Message_Ar = request.message_ar,
                    Message_En = request.message_en,
                    UserId = user,
                    InfoDesc = request.infoDesc,
                    InfoId = request.infoId,
                    IsNafath = false
                };
                var entity = Mapper.MapperObject.Mapper.Map<CREDIT.Auth.Core.Entities.Integeration.Notification.Notification>(notificationDto);
                entity.IsPendding = true;
                await _unitOfWork.Notification.AddAsync(entity, token);
                await _unitOfWork.CompleteAsync(token);
                notificationDto.Id = entity.Id;
                notificationDto.CreateDate = entity.CreateDate;
                var isSent = await _notification.Send(notificationDto, "UserMessages"); 
                if (isSent)
                {
                    entity.IsPendding = false;
                }
            };
            await _unitOfWork.CompleteAsync(token);
        }
        
    }
}

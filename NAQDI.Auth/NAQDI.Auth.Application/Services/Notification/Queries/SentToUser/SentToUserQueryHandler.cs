using MediatR;
using CREDIT.Auth.Core.Dto.IDto.Notification;
using CREDIT.Auth.Core.UnitOfWork;
using CREDIT.Auth.Infrastructure.Notification;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Auth.Application.Services.Ticket.Queries.SentToUser
{


    public class SentToUserQueryHandler : IRequestHandler<SentToUserQuery >
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly INotificationContext _notification;
        public SentToUserQueryHandler(IUnitOfWork unitOfWork, INotificationContext notification)
        {

            _unitOfWork = unitOfWork;
            _notification = notification;
        }

        public async Task Handle(SentToUserQuery request, CancellationToken token)
        {
            NotificationDto notificationDto = new NotificationDto()
            {
                IsRead = false,
                Message_Ar = request.message_ar,
                Message_En = request.message_en,
                UserId = request.userId,
                InfoDesc = request.infoDesc,
                InfoId = request.infoId,
                IsNafath = false,
                Type = request.type
            };
            var entity = Mapper.MapperObject.Mapper.Map<CREDIT.Auth.Core.Entities.Integeration.Notification.Notification>(notificationDto);
            entity.IsPendding = true;
            await _unitOfWork.Notification.AddAsync(entity, token);
            await _unitOfWork.CompleteAsync(token);
            notificationDto.Id = entity.Id;
            notificationDto.CreateDate = entity.CreateDate;
            await _notification.Send(notificationDto, "UserMessages");
        }

    }
}

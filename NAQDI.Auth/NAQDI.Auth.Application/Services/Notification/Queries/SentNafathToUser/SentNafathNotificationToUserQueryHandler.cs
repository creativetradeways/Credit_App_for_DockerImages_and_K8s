using MediatR;
using Microsoft.Extensions.DependencyInjection;
using CREDIT.Auth.Core.Dto.IDto.Notification;
using CREDIT.Auth.Core.UnitOfWork;
using CREDIT.Auth.Infrastructure.Notification;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Auth.Infrastructure.Notification.Hubs;
using Microsoft.AspNetCore.SignalR;
using Newtonsoft.Json;

namespace CREDIT.Auth.Application.Services.Ticket.Queries.SentNafathToUser
{


    public class SentNafathNotificationToUserQueryHandler : IRequestHandler<SentNafathNotificationToUserQuery>
    {
        private readonly IUnitOfWork _unitOfWork;
        //private readonly INotificationContext _notification;
        private readonly IHubContext<RegistrationHub> _notification;
        private readonly IServiceScopeFactory _serviceScopeFactory;
        public SentNafathNotificationToUserQueryHandler(
            IUnitOfWork unitOfWork,
            IHubContext<RegistrationHub> notification,
            IServiceScopeFactory serviceScopeFactory)
        {
            _notification = notification;
            _serviceScopeFactory = serviceScopeFactory;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(SentNafathNotificationToUserQuery request, CancellationToken token)
        {
            using (var scope = _serviceScopeFactory.CreateScope())
            {
                var _uof = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
                NotificationDto notificationDto = new NotificationDto()
                {
                    IsRead = false,
                    Message_Ar = request.message,
                    Message_En = request.message,
                    //UserId = request.userId,
                    SessionId = request.SessionId,
                    IsNafath = true,
                    ClientId = request.clientId
                };
                var entity = Mapper.MapperObject.Mapper.Map<CREDIT.Auth.Core.Entities.Integeration.Notification.Notification>(notificationDto);
                entity.IsPendding = true;
                await _uof.Notification.AddAsync(entity, token);
                await _uof.CompleteAsync(token);
                
                notificationDto.Id = entity.Id;                
                notificationDto.CreateDate = entity.CreateDate;
                //var isSent = await _notification.Send(notificationDto, "UserMessages");//NafathMessage                
                await _notification.Clients.Client(RegistrationHub._connectionId).SendAsync("nafath-signalr-messages", JsonConvert.SerializeObject(notificationDto));

                entity.IsPendding = false;
                await _uof.CompleteAsync(token);

            }
        }
    }
}

using MediatR;
using CREDIT.Auth.Core.UnitOfWork;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Auth.Application.Services.Ticket.Queries.SetAllAsRead
{


    public class SetAllAsReadCommandHandler : IRequestHandler<SetAllAsReadCommand>
    {
        private readonly IUnitOfWork _unitOfWork; 

        public SetAllAsReadCommandHandler(IUnitOfWork unitOfWork)
        {
            this._unitOfWork = unitOfWork; 
        }
        public async Task Handle(SetAllAsReadCommand request, CancellationToken token)
        {
            var userNotifications = await _unitOfWork.Notification.GetAllNotRead(token);
            foreach (var userNotification in userNotifications)
            {
                userNotification.IsRead = true;
            }
            await _unitOfWork.CompleteAsync(token);
        }
    }
}

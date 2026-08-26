using MediatR;
using CREDIT.Auth.Core.UnitOfWork;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Auth.Application.Services.Ticket.Queries.SetAsRead
{


    public class SetAsReadCommandHandler : IRequestHandler<SetAsReadCommand>
    {
        private readonly IUnitOfWork _unitOfWork;
        public SetAsReadCommandHandler(IUnitOfWork unitOfWork)
        {
            this._unitOfWork = unitOfWork;
        }
        public async Task Handle(SetAsReadCommand request, CancellationToken token)
        {
            var entity = await _unitOfWork.Notification.GetByIdAsync(request.notificationId, token);
            entity.IsRead = true;
            await _unitOfWork.CompleteAsync(token);
        }
    }
}

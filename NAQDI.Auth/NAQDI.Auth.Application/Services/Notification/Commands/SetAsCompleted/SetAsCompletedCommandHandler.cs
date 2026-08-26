using MediatR;
using CREDIT.Auth.Core.Global;
using CREDIT.Auth.Core.UnitOfWork;
using CREDIT.Auth.Infrastructure.Identity;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Auth.Application.Services.Ticket.Queries.SetAsCompleted
{


    public class SetAsCompletedCommandHandler : IRequestHandler<SetAsCompletedCommand>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly GlobalInfo _globalInfo;
        private readonly ApplicationUserManager _userManager;


        public SetAsCompletedCommandHandler(IUnitOfWork unitOfWork, GlobalInfo globalInfo, ApplicationUserManager userManger
            )
        {

            this._unitOfWork = unitOfWork;
            this._globalInfo = globalInfo;
            this._userManager = userManger;
        }
        public async Task Handle(SetAsCompletedCommand request, CancellationToken token)
        {
            var entity = await _unitOfWork.Notification.GetByIdAsync(request.notificationId, token);
            entity.Completed = true;
            await _unitOfWork.CompleteAsync(token);
        }
    }
}

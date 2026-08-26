using MediatR;
using Microsoft.AspNetCore.Identity;
using CREDIT.Auth.Application.Services.Ticket.Queries.SentNafathToUser;
using CREDIT.Auth.Application.Services.UseCases;
using CREDIT.Auth.Core;
using CREDIT.Auth.Core.Entities.Identity;
using CREDIT.Auth.Core.Global;
using CREDIT.Auth.Core.Repositories.User;
using CREDIT.Auth.Core.UnitOfWork;
using CREDIT.Auth.Infrastructure.Identity;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Integration.Core.Dto.Integeration.Nafath;
using CREDIT.Integration.Core.Dto.IDto;
using CREDIT.Integration.Application.Services.Interfaces;

namespace CREDIT.Auth.Application.Services.Nafath.Queries.GetNafathPendingStatus
{
    public class NotifyUsersWithNafathSucessStatusQueryHandler : IRequestHandler<NotifyUsersWithNafathSucessStatusQuery>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly GlobalInfo _globalInfo;        
        private readonly IMediator _mediator;        
        private readonly INafathService _service;
        public NotifyUsersWithNafathSucessStatusQueryHandler(            
              IUnitOfWork unitOfWork
            , GlobalInfo globalInfo            
            , IMediator mediator            
            , INafathService service)
        {                       
            this._unitOfWork = unitOfWork;
            this._globalInfo = globalInfo;            
            _mediator = mediator;            
            _service = service;
        }

        public async Task Handle(NotifyUsersWithNafathSucessStatusQuery request, CancellationToken cancellationToken)
        {
            // Get pending Nafath requests in DB, then call nafath retreive status api, then save status to DB
            var output =  await _service.GetStatusOfPendingNafathRequests(cancellationToken);

            //for succeded nafath requests, send signalR notification to users.
            foreach (var item in output)
            {
                if (item.ErrorCode == BaseOutput<RetriveRequestStatusResponseModel>.ErrorCodes.Success)
                {
                    await _mediator.Send(new SentNafathNotificationToUserQuery(item.Result.Status.ToString(), item.Result.UserId, item.Result.ClientId), cancellationToken);
                }
            }
        }
    }
}

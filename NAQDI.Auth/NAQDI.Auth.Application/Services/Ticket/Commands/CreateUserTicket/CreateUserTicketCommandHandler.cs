using System;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Auth.Core.Dto.Tickets;
using CREDIT.Auth.Core.Entities.Tickets;
using CREDIT.Auth.Core.Enum;
using CREDIT.Auth.Core.Global;
using CREDIT.Auth.Core.UnitOfWork;
using CREDIT.Auth.Infrastructure.Identity;
using MediatR;

namespace CREDIT.Auth.Application.Services.Ticket.Queries.CreateUserTicket
{
    public class CreateUserTicketCommandHandler : IRequestHandler<CreateUserTicketCommand, CreateUserTicketOutputDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly GlobalInfo _globalInfo;
        private readonly IApplicationUserManager _userManager;


        public CreateUserTicketCommandHandler(IUnitOfWork unitOfWork, GlobalInfo globalInfo, IApplicationUserManager userManger
            )
        {

            this._unitOfWork = unitOfWork;
            this._globalInfo = globalInfo;
            this._userManager = userManger;
        }
        public async Task<CreateUserTicketOutputDto> Handle(CreateUserTicketCommand request, CancellationToken token)
        {
            var output = new CreateUserTicketOutputDto();

            var user = await _userManager.GetUserByIdAsync(_globalInfo.UserId);
            if (user == null)
                throw new AppException(Core.Enum.AuthExceptionEnum.UserNotFound);

            var usrTicket = UserTicket.Create
            (
                UserDescription: request.request.UserDescription,
                CreateDate: DateTime.Now,
                CreateUser: user.Id,
                CreateUserName: user.UserName,
                TicketTypeId: request.request.TicketTypeId,
                ProductTypeId: request.request.ProductTypeId,
                TicketPriorityId: request.request.TicketPriorityId,
                TicketSourceId: TicketSourceEnum.App,
                TicketStatusId: TicketStatusEnum.Opened
            );
            await _unitOfWork.UserTickets.AddAsync(usrTicket, token);
            await _unitOfWork.CompleteAsync(token);

            usrTicket.TicketNumber = $"TKT-{usrTicket.Id:D4}";

            await _unitOfWork.CompleteAsync(token);

            output.Status = true;
            return output;
        }
    }
}

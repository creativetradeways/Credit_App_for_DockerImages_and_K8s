using MediatR;
using CREDIT.Auth.Core.Dto.Tickets;
using CREDIT.Auth.Core.Global;
using CREDIT.Auth.Core.UnitOfWork;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Auth.Application.Services.Ticket.Queries.GetAllUserTickets
{


    public class GetAllUserTicketsQueryHandler : IRequestHandler<GetAllUserTicketsQuery, ICollection<GetAllUserTicketsOutputDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly GlobalInfo _globalInfo;
        public GetAllUserTicketsQueryHandler(IUnitOfWork unitOfWork, GlobalInfo globalInfo)
        {

            _unitOfWork = unitOfWork;
            _globalInfo = globalInfo;
        }

        public async Task<ICollection<GetAllUserTicketsOutputDto>> Handle(GetAllUserTicketsQuery request, CancellationToken token)
        {
            var tickets = Mapper.MapperObject.Mapper.Map<List<GetAllUserTicketsOutputDto>>(await _unitOfWork.UserTickets.GetAllUserTickets(_globalInfo.UserId, token));
            return tickets;
        }
    }
}

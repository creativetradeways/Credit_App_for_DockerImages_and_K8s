using MediatR;
using CREDIT.Auth.Core.Dto.Tickets;
using CREDIT.Auth.Core.UnitOfWork;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Auth.Application.Services.Ticket.Queries.GetAllTicketTypes
{


    public class GetAllTicketTypesQueryHandler : IRequestHandler<GetAllTicketTypesQuery, ICollection<GetTicketTypeOutPutDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        public GetAllTicketTypesQueryHandler(IUnitOfWork unitOfWork)
        {

            _unitOfWork = unitOfWork;
        }

        public async Task<ICollection<GetTicketTypeOutPutDto>> Handle(GetAllTicketTypesQuery request, CancellationToken token)
        {
            var tickettypes = Mapper.MapperObject.Mapper.Map<List<GetTicketTypeOutPutDto>>(await _unitOfWork.ticketType.GetAllAsync(token));
            return tickettypes;
        }
        
    }
}

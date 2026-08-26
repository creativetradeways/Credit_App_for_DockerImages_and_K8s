using MediatR;
using CREDIT.Auth.Core.Dto.IDto.Notification;
using CREDIT.Auth.Core.UnitOfWork;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Auth.Application.Services.Ticket.Queries.GetAllPendding
{


    public class GetAllPenddingQueryHandler : IRequestHandler<GetAllPenddingQuery, NotificationDto[]>
    {
        private readonly IUnitOfWork _unitOfWork;
        public GetAllPenddingQueryHandler(IUnitOfWork unitOfWork)
        {

            _unitOfWork = unitOfWork;
        }

        public async Task<NotificationDto[]> Handle(GetAllPenddingQuery request, CancellationToken token)
        {
            var result = await _unitOfWork.Notification.GetAllPenddingAsync(token);
            foreach (var item in result)
            {
                item.IsPendding = false;

            }
            await _unitOfWork.CompleteAsync(token);
            var response = Mapper.MapperObject.Mapper
                .Map<NotificationDto[]>(result);

            return response;
        }
        
    }
}

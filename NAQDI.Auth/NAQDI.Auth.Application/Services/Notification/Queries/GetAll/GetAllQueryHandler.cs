using MediatR;
using CREDIT.Auth.Core.Dto.IDto;
using CREDIT.Auth.Core.Dto.IDto.Notification;
using CREDIT.Auth.Core.UnitOfWork;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Auth.Application.Services.Ticket.Queries.GetAll
{


    public class GetAllQueryHandler : IRequestHandler<GetAllQuery, PagingNotificationResultDto<NotificationDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        public GetAllQueryHandler(IUnitOfWork unitOfWork)
        {

            _unitOfWork = unitOfWork;
        }

        public async Task<PagingNotificationResultDto<NotificationDto>> Handle(GetAllQuery request, CancellationToken token)
        {
            var result = await _unitOfWork.Notification.GetAllAsync(request.notificationPagingInputDto, token);
            var list = Mapper.MapperObject.Mapper.Map<IList<NotificationDto>>(result.Result);

            var response = new PagingNotificationResultDto<NotificationDto>
            {
                Result = list,
                Total = result.Total,
            };
            return response;
        }
        
    }
}

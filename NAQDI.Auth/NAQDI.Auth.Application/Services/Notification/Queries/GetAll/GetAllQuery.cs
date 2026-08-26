using MediatR;
using CREDIT.Auth.Core.Dto.Authentication.Input;
using CREDIT.Auth.Core.Dto.Authentication.OutPut;
using CREDIT.Auth.Core.Dto.IDto.Notification;
using CREDIT.Auth.Core.Dto.Tickets;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks; 
using CREDIT.Auth.Core.Dto.IDto; 

namespace CREDIT.Auth.Application.Services.Ticket.Queries.GetAll 
{
    public record GetAllQuery(NotificationPagingInputDto notificationPagingInputDto) : IRequest<PagingNotificationResultDto<NotificationDto>>
    {
    }
}

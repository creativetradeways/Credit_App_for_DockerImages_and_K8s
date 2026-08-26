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

namespace CREDIT.Auth.Application.Services.Ticket.Queries.GetAllPendding
{
    public record GetAllPenddingQuery() : IRequest<NotificationDto[]>
    {
    }
}

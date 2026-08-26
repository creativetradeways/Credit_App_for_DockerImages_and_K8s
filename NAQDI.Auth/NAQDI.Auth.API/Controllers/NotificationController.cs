using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using CREDIT.Auth.Core.Dto.Authentication.Input;
using CREDIT.Auth.Core.Dto.Authentication.OutPut;
using CREDIT.Auth.Core.Dto.IDto.Notification;
using CREDIT.Auth.Core.Dto.IDto;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using CREDIT.Auth.API.Filters;
using Microsoft.AspNetCore.SignalR;
using CREDIT.Auth.API.Hubs;
using CREDIT.Auth.Application.Services.UseCases;
using System.Linq;
using System.Collections.Generic;
using System.Threading;
using MediatR;
using CREDIT.Auth.Application.Services.Ticket.Queries.SetAsRead;
using CREDIT.Auth.Application.Services.Ticket.Queries.SetAsCompleted;
using CREDIT.Auth.Application.Services.Ticket.Queries.GetAll;
using CREDIT.Auth.Application.Services.Ticket.Queries.GetAllPendding;
using CREDIT.Auth.Application.Services.Ticket.Queries.SetAllAsRead;
using CREDIT.Auth.Infrastructure.Notification.Hubs;

namespace CREDIT.Auth.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class NotificationController : ControllerBase
    {
        private readonly IMediator _mediator;
        private IHubContext<NotificationHub> _hub;

        public NotificationController(IHubContext<NotificationHub> hub, IMediator mediator)
        {
            _hub = hub;
            _mediator = mediator;
        }


        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize]
        public async Task<ActionResult> SetAsRead(long notificationId, CancellationToken token)
        {
            await _mediator.Send(new SetAsReadCommand(notificationId ), token);
            return Ok();
        }


        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize]
        public async Task<ActionResult> SetAsCompleted(long notificationId, CancellationToken token)
        {
            await _mediator.Send(new SetAsCompletedCommand(notificationId), token);
            return Ok();
        }



        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize]
        public async Task<PagingNotificationResultDto<NotificationDto>> GetAll([FromBody] NotificationPagingInputDto notificationPagingInputDto, CancellationToken token)
        {
            return await _mediator.Send(new GetAllQuery(notificationPagingInputDto), token);
        }


        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize]
        public async Task<NotificationDto[]> GetAllPendding(  CancellationToken token)
        {
            return await _mediator.Send(new GetAllPenddingQuery(),token);
        }

        [AppAuthorize]
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        public async Task SetAllAsRead( CancellationToken token)
        {
            await _mediator.Send(new SetAllAsReadCommand(),token);
        }

 
    }
}

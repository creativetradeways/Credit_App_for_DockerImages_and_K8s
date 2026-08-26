using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Auth.API.Filters;
using CREDIT.Auth.Application.Services.Ticket.Queries.CreateUserTicket;
using CREDIT.Auth.Application.Services.Ticket.Queries.GetAllTicketTypes;
using CREDIT.Auth.Application.Services.Ticket.Queries.GetAllUserTickets;
using CREDIT.Auth.Application.Services.UseCases;
using CREDIT.Auth.Core.Dto.Tickets;
using CREDIT.Auth.Core.Entities.Tickets;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Serilog;

namespace CREDIT.PersonalLoan.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [AppAuthorize]
    public class TicketController : ControllerBase
    {
        private readonly IMediator _mediator;

        public TicketController(IMediator mediator)
        {
            this._mediator = mediator;
        }

        [HttpGet]
        [AllowAnonymous]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        public async Task<ActionResult<List<GetAllUserTicketsOutputDto>>> GetAllUserTickets(  CancellationToken token)
        {
            var output = await _mediator.Send(new GetAllUserTicketsQuery(), token); 
            return Ok(output); 
        }


        [HttpPost]
        [AppAuthorize]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        public async Task<ActionResult<CreateUserTicketOutputDto>> CreateUserTicket(CreateUserTicketInputDto model, CancellationToken token)
        {

            CreateUserTicketOutputDto output = await _mediator.Send(new CreateUserTicketCommand(model), token); 
             return Ok(output);
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AllowAnonymous]

        public async Task<ActionResult<List<GetTicketTypeOutPutDto>>> GetTicketType(  CancellationToken token)
        {
            var output = await _mediator.Send(new GetAllTicketTypesQuery(), token);  
            return Ok(output);
        }
    }
}

using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using CREDIT.PropertyLoan.API.Filters;
using CREDIT.PropertyLoan.Application.Services.UseCases;
using System.Threading;
using MediatR;
using CREDIT.PropertyLoan.Application.Services.AccountCreation.Commands.InitAccountCreation;
using CREDIT.PropertyLoan.Application.Services.AccountCreation.Commands.SubmitAccountCreation;
using CREDIT.PropertyLoan.Application.Services.AccountCreation.Commands.AccountActivationNotification;
using CREDIT.Application.DTO.Dto.AccountCreation.Input;
using CREDIT.Application.DTO.Dto.AccountCreation.Output;

namespace CREDIT.PropertyLoan.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [AppAuthorize]
    public class AccountCreationController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AccountCreationController(IMediator mediator)
        {
            _mediator = mediator;
        }


        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize]

        public async Task<ActionResult<AccountCreationDTO>> InitAccountCreation(InitAccountCreationInputDto model, CancellationToken token)
        {
            AccountCreationDTO output = await _mediator.Send(new InitAccountCreationCommand(model), token);
            return Ok(output);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize]
        public async Task<ActionResult<SubmitAccountCreationOutputDto>> SubmitAccountCreation(SubmitAccountCreationInputDto model, CancellationToken token)
        {
            SubmitAccountCreationOutputDto output = await _mediator.Send(new SubmitAccountCreationCommand(model), token);
            return Ok(output);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize]
        public async Task<ActionResult<AccountActivationNotificationOutput>> AccountActivationNotification(AccountActivationNotificationInputDto model, CancellationToken token)
        {
            AccountActivationNotificationOutput output = await _mediator.Send(new AccountActivationNotificationCommand(model), token);
            return Ok(output);
        }

    }
}

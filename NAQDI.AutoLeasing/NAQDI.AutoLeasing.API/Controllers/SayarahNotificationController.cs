using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using CREDIT.Core.Dto.Integraion.Funding;
using CREDIT.Core.Dto.Notification.Output;
using System.Threading.Tasks;
using CREDIT.AutoLeasing.API.Filters;
using Microsoft.AspNetCore.Authorization;
using CREDIT.AutoLeasing.Application.Services.UseCases;
using System.Threading;
using CREDIT.AutoLeasing.Application.Services.Funding.Commands;
using MediatR;
using CREDIT.Application.DTO.Dto.Notification.Input;
using CREDIT.Application.DTO.Dto.Notification.Output;

namespace CREDIT.AutoLeasing.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SayarahNotificationController : ControllerBase
    {
        private readonly IMediator _mediator;
        public SayarahNotificationController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [NotificationAuthorization]
        public async Task<ActionResult<NotificationOutputDto>> ExtractingPlateAndFormFromTrafficNotification(ExtractingPlateInputDto input, CancellationToken token)
        {
            NotificationOutputDto output = await _mediator.Send(new ExtractingPlateAndFormTrafficNotificationCommand(input),token);
            return Ok(output);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [NotificationAuthorization]
        public async Task<ActionResult<NotificationOutputDto>> CarDeliverdNotification(CarDeliverdInputDto input, CancellationToken token)
        {
            NotificationOutputDto output = await _mediator.Send(new CarDeliverdNotificationCommand(input), token);
            return Ok(output);
        }



    }
}

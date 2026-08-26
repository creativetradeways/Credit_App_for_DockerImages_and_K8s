using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using CREDIT.CreditCard.Application.Services.UseCases;
using System.Threading.Tasks;
using CREDIT.CreditCard.API.Filters;
using Microsoft.AspNetCore.Authorization;
using CREDIT.Core.Dto.Integraion.Funding;
using System.Threading;
using CREDIT.CreditCard.Application;
using CREDIT.CreditCard.Application.Services.AttachmentNotificationRequestC.Commands.RequestAttachmentsNotification;
using MediatR;
using CREDIT.CreditCard.Application.Services.Funding.Queries;
using CREDIT.CreditCard.Application.Services.Funding.Commands;
using CREDIT.Application.DTO.Dto.Notification.Input;
using CREDIT.Application.DTO.Dto.Notification.Output;

namespace CREDIT.CreditCard.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController] 
    public class PrividerNotificationController : ControllerBase
    { 
         private readonly IMediator _mediator;

        public PrividerNotificationController(  
            IMediator mediator
            )
        {  
            _mediator   = mediator;
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        //[NotificationAuthorization]  
        public async Task<ActionResult<NotificationOutputDto>> GetFundingNotification(FundingResponseDto input, CancellationToken token)
        {
            NotificationOutputDto output = await _mediator.Send(new GetFundingByNotificationCommand(input, Constants.ProductTypeId), token);
            return Ok(output);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [NotificationAuthorization]
        public async Task<ActionResult<NotificationOutputDto>> ProductDeliverNotification(ProductDeliverNotificationInputDto input, CancellationToken token)
        {
            NotificationOutputDto output = await _mediator.Send(new ProductDeliverNotificationCommand(input), token);
            return Ok(output);
        }

        //[HttpPost]
        //[ProducesResponseType(StatusCodes.Status200OK)]
        //[Route("[action]")]
        //[NotificationAuthorization]
        //public async Task<ActionResult<NotificationOutput>> CommissionTransferNotification(CommissionTransferNotificationInput input, CancellationToken token )
        //{
        //    NotificationOutput output = await _fundingService.CommissionTransferNotification(input);
        //    return Ok(output);
        //}



        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [NotificationAuthorization]
        public async Task<ActionResult<NotificationOutputDto>> RequestAttachments([FromBody] RequestAttachmentsInputDto input, CancellationToken token)
        {
            NotificationOutputDto output = await _mediator.Send(new RequestAttachmentsNotificationQuery(input, Constants.ProductTypeId), token);
            return Ok(output);
        }

        //[HttpPost]
        //[ProducesResponseType(StatusCodes.Status200OK)]
        //[Route("[action]")] 
        //public async Task<ActionResult<NotificationOutputDto>> SubmitSignedContractsByNafithNotification([FromBody] SignNafithContractNotificationInPutDto input, CancellationToken token)
        //{
        //    NotificationOutputDto output = await _mediator.Send(new AddSignedContractsByNafithNotificationCommand(input, Constants.ProductTypeId), token);
        //    return Ok(output);
        //}

    }
}

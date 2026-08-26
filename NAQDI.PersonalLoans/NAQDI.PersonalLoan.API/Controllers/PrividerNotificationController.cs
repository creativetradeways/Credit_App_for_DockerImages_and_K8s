using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using CREDIT.Core.Dto.Integraion.Funding;
using CREDIT.PersonalLoan.Application.Services.UseCases;
using System.Threading.Tasks;
using CREDIT.PersonalLoan.API.Filters;
using Microsoft.AspNetCore.Authorization;
using System.Threading;
using YamlDotNet.Core.Tokens;
using Newtonsoft.Json.Linq;
using MediatR;
using CREDIT.PersonalLoan.Application.Services.AttachmentNotificationRequestC.Commands.RequestAttachmentsNotification;
using CREDIT.PersonalLoan.Application.Services.Funding.Queries;
using CREDIT.PersonalLoan.Application.Services.Funding.Commands;
using CREDIT.Application.DTO.Dto.Notification.Input;
using CREDIT.Application.DTO.Dto.Notification.Output;

namespace CREDIT.PersonalLoan.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController] 
    public class PrividerNotificationController : ControllerBase
    {  
        private readonly IMediator _mediator;

        public PrividerNotificationController(  
             IMediator mediator)
        {  
            _mediator = mediator;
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

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [NotificationAuthorization]
        public async Task<ActionResult<NotificationOutputDto>> CommissionTransferNotification(CommissionTransferNotificationInputDto input, CancellationToken token)
        {
            NotificationOutputDto output = await _mediator.Send(new CommissionTransferNotificationCommand(input), token);
            return Ok(output);
        }

       

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [NotificationAuthorization]
        public async Task<ActionResult<NotificationOutputDto>> RequestAttachments([FromBody] RequestAttachmentsInputDto input, CancellationToken token)
        {
            NotificationOutputDto output = await _mediator.Send(new  RequestAttachmentsNotificationQuery(input, Constants.ProductTypeId), token);
            return Ok(output);
        }


        //[HttpPost]
        //[ProducesResponseType(StatusCodes.Status200OK)]
        //[Route("[action]")]

        //public async Task<ActionResult<NotificationOutputDto>> SignedNafith([FromBody] SignNafithContractNotificationInPutDto input, CancellationToken token)
        //{
        //    NotificationOutputDto output = await _mediator.Send(new AddSignedContractsByNafithNotificationCommand(input, Constants.ProductTypeId), token);
        //    return Ok(output);
        //}

    }
}

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using CREDIT.AutoLeasing.API.Filters;
using CREDIT.AutoLeasing.Application.Services.UseCases;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.AutoLeasing.Application;
using MediatR;
using CREDIT.AutoLeasing.Application.Services.AttachmentNotificationRequestC.Commands.GetAttachmentNotificationDetails;
using CREDIT.AutoLeasing.Application.Services.AttachmentNotificationRequestC.Commands.UploadAttachment;
using CREDIT.AutoLeasing.Application.Services.Funding.Commands;
using CREDIT.Application.DTO.Dto.Profile.Input;
using CREDIT.Application.DTO.Dto.Profile.Output;
using CREDIT.Application.DTO.Dto.Attachment.Input;
using CREDIT.Application.DTO.Dto.Attachment.Output;

namespace CREDIT.AutoLeasing.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [AppAuthorize]
    public class AttachmentController : ControllerBase
    {           
        private readonly IMediator _mediator;



        public AttachmentController(   IMediator mediator)
        {  
            this._mediator = mediator;
        }

        [HttpPost]
        [AppAuthorize]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        public async Task<ActionResult<List<GetAttachmentNotificationOutputDto>>> GetAttachmentNotification(GetAttachmentNotificationInputDto input, CancellationToken token)
        {
            var output = await _mediator.Send(new GetAttachmentNotificationDetailsQuery(input),token);
            return Ok(output);
        } 

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        public async Task<ActionResult<UploadAttachmentOutputDto>> UploadAttachment(List<UploadAttachmentInputDto> input, CancellationToken token)
        {
            var output = await _mediator.Send(new UploadAttachmentCommand(input, Constants.ProductTypeId),token);
            return Ok(output);
        }

        #region Upload Funding attachments

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        public async Task<ActionResult<UploadAttachmentOutputDto>> UploadFundingAttachment(List<UploadFundingAttachmentInputDto> input, CancellationToken token)
        {
            var output = await _mediator.Send(new UploadFundingFilesCommand(input , Constants.ProductTypeId),token);
            return Ok(output);
        }
        #endregion
    }
}

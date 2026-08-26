using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using CREDIT.PersonalLoan.API.Filters;
using CREDIT.PersonalLoan.Application.Services.UseCases;
using CREDIT.Core.Dto.Funding.Output;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Threading;
using MediatR;
using CREDIT.PersonalLoan.Application.Services.AttachmentNotificationRequestC.Commands.GetAttachmentNotificationDetails;
using CREDIT.PersonalLoan.Application.Services.AttachmentNotificationRequestC.Commands.UploadAttachment;
using CREDIT.Application.DTO.Dto.Profile.Input;
using CREDIT.Application.DTO.Dto.Profile.Output;
using CREDIT.Application.DTO.Dto.Attachment.Input;
using CREDIT.Application.DTO.Dto.Attachment.Output;

namespace CREDIT.PersonalLoan.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [AppAuthorize]
    public class AttachmentController : ControllerBase
  {

        private readonly IMediator _mediator;

        public AttachmentController(IMediator mediator)
        {
            _mediator = mediator;
        } 
        [HttpPost]
        [AppAuthorize]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        public async Task<ActionResult<List<GetAttachmentNotificationOutputDto>>> GetAttachmentNotification(GetAttachmentNotificationInputDto input, CancellationToken token)
        {
            var output = await _mediator.Send(new  GetAttachmentNotificationDetailsQuery(input), token);
            return Ok(output);
        } 

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        public async Task<ActionResult<UploadAttachmentOutputDto>> UploadAttachment(List<UploadAttachmentInputDto> input, CancellationToken token)
        {
            var output = await _mediator.Send(new  UploadAttachmentCommand(input, Constants.ProductTypeId ) , token);
            return Ok(output);
        }
         
    }
}

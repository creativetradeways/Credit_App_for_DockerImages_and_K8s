using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using CREDIT.CreditCard.API.Filters;
using CREDIT.CreditCard.Application.Services.UseCases;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.CreditCard.Application;
using MediatR;
using CREDIT.CreditCard.Application.Services.Profile.Queries.GetActiveUserFundingRequest;
using CREDIT.CreditCard.Application.Services.Profile.Queries.GetUserStatistics;
using CREDIT.CreditCard.Application.Services.Profile.Queries.GetUserInfo;
using CREDIT.CreditCard.Application.Services.AttachmentNotificationRequestC.Commands.GetAttachmentNotificationDetails;
using CREDIT.CreditCard.Application.Services.Funding.Queries;
using CREDIT.Application.DTO.Dto.Profile.Input;
using CREDIT.Application.DTO.Dto.Profile.Output;

namespace CREDIT.CreditCard.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [AppAuthorize]
    public class ProfileController : ControllerBase
    {
        private readonly IMediator _mediator; 


        public ProfileController(IMediator mediator  )
        {
            _mediator = mediator; 
        }
         
       
        [HttpGet] 
        [ProducesResponseType(StatusCodes.Status200OK)]
        //[AppAuthorize]
        [Route("[action]")] 
        public async Task<ActionResult<List<GetActiveFundingRequestsOutputDto>>> GetActiveFundingRequests(  CancellationToken token)
        {
            List<GetActiveFundingRequestsOutputDto> output = await _mediator.Send(new GetActiveFundingRequestsCommand(Constants.ProductTypeId), token);
            return Ok(output);
        }

        [HttpPost]
        //[AppAuthorize]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        public async Task<ActionResult<List<GetActiveUserFundingRequestOutputDto>>> GetActiveUserFundingRequest(  CancellationToken token)
        {
            var output = await _mediator.Send(new GetActiveUserFundingRequestQuery(Constants.ProductTypeId), token);             
            return Ok(output);
        }


        [HttpGet]
        //[AppAuthorize]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        public async Task<ActionResult<GetUserStatisticsOutputDto>> GetUserStatistics(  CancellationToken token)
        {
            var output = await _mediator.Send(new GetUserStatisticsQuery(Constants.ProductTypeId), token); 
            return Ok(output);
        }

        [HttpGet]
        //[AppAuthorize]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        public async Task<ActionResult<GetUserInfoOutputDto>> GetUserInfo(  CancellationToken token) 
        {
            var output = await _mediator.Send(new GetUserInfoQuery(), token);             
            return Ok(output);
        }

        
        [HttpPost]
        [AppAuthorize]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        public async Task<ActionResult<List<GetAttachmentNotificationOutputDto>>> GetAttachmentNotification(GetAttachmentNotificationInputDto input, CancellationToken token)
        {
            var output = await _mediator.Send(new GetAttachmentNotificationDetailsQuery(input), token);
            return Ok(output);
        }

        [HttpPost]
        [AppAuthorize]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        public async Task<ActionResult<List<List<GetProfileFundingOutPutDto>>>> GetLastUserFundingResponses( CancellationToken token)
        {
            var output = await _mediator.Send(new GetLastUserFundingResponsesQuery(Constants.ProductTypeId), token);             
            return Ok(output);
        }

        [AppAuthorize]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpPost("[action]/{referenceId}")]
        public async Task<ActionResult<GetProfileFundingOutPutDto>> GetLastUserFundingResponses(string referenceId, CancellationToken token)
        {
            var output = await _mediator.Send(new GetLastUserFundingResponseQuery(referenceId, Constants.ProductTypeId), token);
            return Ok(output);
        }
    }
}

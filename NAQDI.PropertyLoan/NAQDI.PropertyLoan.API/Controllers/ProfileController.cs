using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using CREDIT.PropertyLoan.API.Filters;
using CREDIT.PropertyLoan.Application.Services.UseCases;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Threading;
using CREDIT.PropertyLoan.Application;
using MediatR;
using CREDIT.PropertyLoan.Application.Services.Profile.Queries.GetActiveUserFundingRequest;
using CREDIT.PropertyLoan.Application.Services.Profile.Queries.GetUserStatistics;
using CREDIT.PropertyLoan.Application.Services.Profile.Queries.GetUserInfo;
using CREDIT.PropertyLoan.Application.Services.Funding.Queries;
using CREDIT.PropertyLoan.Application.Services.AttachmentNotificationRequestC.Commands.GetAttachmentNotificationDetails;
using CREDIT.Application.DTO.Dto.Profile.Input;
using CREDIT.Application.DTO.Dto.Profile.Output;

namespace CREDIT.PropertyLoan.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [AppAuthorize]
    public class ProfileController : ControllerBase
    {
        private readonly IMediator _mediator;
          


        public ProfileController(IMediator mediator )
        {
            this._mediator = mediator;  
        }


        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        //[AppAuthorize]
        [Route("[action]")]
        public async Task<ActionResult<List<GetActiveFundingRequestsOutputDto>>> GetActiveFundingRequests(CancellationToken token)
        {
            List<GetActiveFundingRequestsOutputDto> output = await _mediator.Send(new  GetActiveFundingRequestsCommand(Constants.ProductTypeId), token);
            return Ok(output);
        }

        [HttpPost]
        //[AppAuthorize]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        public async Task<ActionResult<List<GetActiveUserFundingRequestOutputDto>>> GetActiveUserFundingRequest(CancellationToken token)
        {
            var output = await _mediator.Send(new GetActiveUserFundingRequestQuery(Constants.ProductTypeId), token);
            return Ok(output);
        }


        [HttpGet]
        //[AppAuthorize]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        public async Task<ActionResult<GetUserStatisticsOutputDto>> GetUserStatistics(CancellationToken token)
        {
            var output = await _mediator.Send(new GetUserStatisticsQuery(Constants.ProductTypeId), token);
            return Ok(output);
        }

        [HttpGet]
        //[AppAuthorize]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        public async Task<ActionResult<GetUserInfoOutputDto>> GetUserInfo(CancellationToken token)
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
            var output = await _mediator.Send(new  GetAttachmentNotificationDetailsQuery(input), token);
            return Ok(output);
        }


    }
}

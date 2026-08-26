using CREDIT.Application.DTO.Dto.Statistics.Output;
using CREDIT.CreditCard.API.Filters;
using CREDIT.CreditCard.Application.Services.RequestsStatus.Queries;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.CreditCard.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //[AppAuthorize]
    public class RequestsStatusController : Controller
    {
        private readonly IMediator _mediator;

        public RequestsStatusController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize]
        public async Task<ActionResult<RequestStatisticsResultOutput>> GetRequestStatistics(CancellationToken token = default)
        {
            var result = await _mediator.Send(new GetRequestStatusCommand(), token);
            return Ok(result);
        }
    }
}

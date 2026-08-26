using MediatR;
using Microsoft.AspNetCore.Mvc;
using Credit.Dashboard.API.Filters;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;
using System.Threading;
using Credit.Dashboard.Application.Services.Statistics.Queries;
using CREDIT.Application.DTO.Dto.Statistics.Input;
using CREDIT.Application.DTO.Dto.Statistics.Output;

namespace Credit.Dashboard.API.Controllers
{

	[Route("api/[controller]")]
	[ApiController]
	[AppAuthorize]
	public class StatisticsController : Controller
	{
		private readonly IMediator _mediator;

		public StatisticsController(IMediator mediator)
		{
			_mediator = mediator;
		}

		[HttpGet]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[Route("[action]")]
		[AppAuthorize]
		public async Task<ActionResult<RequestStatisticsResultOutput>> GetRequestStatistics( [FromQuery] StatisticsFilterInput filter, CancellationToken token = default)
		{
			var result = await _mediator.Send(new GetRequestStatisticsQuery(filter), token);
			return Ok(result);
		}
	}
}

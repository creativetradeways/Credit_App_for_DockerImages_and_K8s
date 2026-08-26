using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Credit.Dashboard.API.Filters;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Threading;
using MediatR;
using Credit.Dashboard.Application.Services.Providers.Queries.GetProviderList;
using Credit.Dashboard.Application.Services.Providers.Queries;
using Credit.Dashboard.Application.Services.ForbiddenCountries.Queries.GetForbiddenCountries;
using Credit.Dashboard.Application.Services.CreditAssessments.Commands;
using CREDIT.Application.DTO.Dto.Providers.Output;

namespace Credit.Dashboard.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [AppAuthorize]
    public class ForbiddenCountriesController : Controller
    {
        private readonly IMediator _mediator;

		public ForbiddenCountriesController(IMediator mediator)
		{
			_mediator = mediator;
		}

		[HttpGet]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[Route("[action]")]
		public async Task<ActionResult<GetProviderNameDto>> Get(CancellationToken token)
		{
			var output = await _mediator.Send(new GetForbiddenCountriesQuery(), token);
			return Ok(output);
		}

		[HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        public async Task<ActionResult<List<GetProviderListOutputDto>>> Update([FromBody] List<int> forbiddenCountries, CancellationToken token)
        {
            bool output = await _mediator.Send(new UpdateForbiddenCountriesCmd(forbiddenCountries), token);
            return Ok(output);
        }
    }
}

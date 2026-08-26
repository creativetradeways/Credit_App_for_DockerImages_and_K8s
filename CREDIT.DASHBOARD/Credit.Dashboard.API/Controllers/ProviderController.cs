using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Credit.Dashboard.API.Filters;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Threading;
using MediatR;
using Credit.Dashboard.Application.Services.Providers.Queries.GetProviderList;
using Credit.Dashboard.Application.Services.Providers.Queries;
using CREDIT.Application.DTO.Dto.Providers.Output;
using Microsoft.AspNetCore.Authorization;

namespace Credit.Dashboard.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [AppAuthorize]
    public class ProviderController : Controller
    {
        private readonly IMediator _mediator;

		public ProviderController(IMediator mediator)
		{
			_mediator = mediator;
		}

		[HttpGet]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[Route("[action]")]
        [AllowAnonymous]
		public async Task<ActionResult<GetProviderNameDto>> GetProviderName(CancellationToken token)
		{
			var output = await _mediator.Send(new GetProviderNameQuery(), token);
			return Ok(output);
		}

		[HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        public async Task<ActionResult<List<GetProviderListOutputDto>>> GetProviderList(CancellationToken token)
        {
            List<GetProviderListOutputDto> output = await _mediator.Send(new GetProviderListQuery(), token);
            return Ok(output);
        }
    }
}

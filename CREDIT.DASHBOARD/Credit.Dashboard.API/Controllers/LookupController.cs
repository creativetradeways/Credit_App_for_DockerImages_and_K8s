using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Credit.Dashboard.API.Filters;
using CREDIT.Application.DTO.Dto.Lookup.Output;
using CREDIT.Application.Lookups.Queries;
using CREDIT.Application.Lookups.Queries.GetAllJobSectors;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Credit.Dashboard.API.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	[AppAuthorize]
	public class LookupController : Controller
	{
		private readonly IMediator _mediator;

		public LookupController(IMediator mediator)
		{
			_mediator = mediator;
		}

		[HttpGet]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[Route("[action]")]

		public async Task<ActionResult<List<GetJobSectorOutputDto>>> GetJobSector([FromQuery]int clientTypeId, CancellationToken token)
		{
			return Ok(await _mediator.Send(new GetJobSectorQuery(clientTypeId.ToString()), token));
		}

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]

        public async Task<ActionResult<List<GetJobSectorOutputDto>>> GetAllJobSectors(CancellationToken token)
        {
            return Ok(await _mediator.Send(new GetAllJobSectorsQuery(), token));
        }

        [HttpGet]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[Route("[action]")]	
		public async Task<ActionResult<List<GetProductTypeOutputDto>>> GetProductType(CancellationToken token)
		{
			return Ok(await _mediator.Send(new GetProductTypeQuery(), token));
		}		
		
		[HttpGet]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[Route("[action]")]		
		public async Task<ActionResult<List<GetClientIdTypeOutputDto>>> GetClientIdType(CancellationToken token)
		{
			return Ok(await _mediator.Send(new GetClientIdTypeQuery(), token));
		}

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        public async Task<ActionResult<List<GetMilitaryJobTitleOutputDto>>> GetMilitaryJobTitle(CancellationToken token)
        {
            return Ok(await _mediator.Send(new GetMilitaryJobTitleQuery(), token));
        }
    }
}

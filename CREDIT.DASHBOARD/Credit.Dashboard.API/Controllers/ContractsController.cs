using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System.Threading;
using CREDIT.Core.Entities.Dto;
using Credit.Dashboard.API.Filters;
using Credit.Dashboard.Application.Services.Contracts.Queries.GetContracts;
using System.Collections.Generic;
using Credit.Dashboard.Application.Services.Contracts.Queries.GetContract;

namespace Credit.Dashboard.API.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	[AppAuthorize]

	public class ContractsController : Controller
	{
		private readonly IMediator _mediator;

		public ContractsController(IMediator mediator)
		{
			_mediator = mediator;
		}

		[HttpGet]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[Route("[action]")]
		[AppAuthorize]
		public async Task<ActionResult<List<ContractDTO>>> GetContractsList(CancellationToken token)
		{
			List<ContractDTO> output = await _mediator.Send(new GetContractsListQuery(), token);
			return Ok(output);
		}		
		
		[HttpGet]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[Route("[action]")]
		[AppAuthorize]
		public async Task<ActionResult<ContractDTO>> GetContractByReferenceId([FromQuery] string referenceId, CancellationToken token)
		{
            ContractDTO output = await _mediator.Send(new GetContractQuery(referenceId), token);
			return Ok(output);
		}				
	}
}

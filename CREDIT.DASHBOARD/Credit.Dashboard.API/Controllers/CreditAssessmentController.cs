using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Credit.Dashboard.API.Filters;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Threading;
using MediatR;
using Credit.Dashboard.Application.Services.CreditAssessments.Commands;
using CREDIT.Core.Dto.NQDI;
using CREDIT.Core.Dto;
using Credit.Dashboard.Application.Services.CreditAssessments.Queries.GetProviderAcceptanceCriteriaById;
using Credit.Dashboard.Application.Services.CreditAssessments.Queries;
using Credit.Dashboard.Application.Services.CreditAssessments.Commands.DeleteProviderAcceptanceCriteria;
using CREDIT.Application.DTO.Dto.CreditAssessment.Input;
using CREDIT.Application.DTO.Dto.CreditAssessment.Output;

namespace Credit.Dashboard.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [AppAuthorize]    
    public class CreditAssessmentController : Controller
    {
        private readonly IMediator _mediator;

        public CreditAssessmentController(IMediator mediator)
        {
            _mediator = mediator;
        }

        //[HttpGet]
        //[ProducesResponseType(StatusCodes.Status200OK)]
        //[Route("[action]")]
        //public async Task<ActionResult<List<CreditAssessmentProvidersOutputDto>>> CheckUserFinalElegibility(string userId, int productTypeId, string externalId, CancellationToken token)
        //{
        //    List<CreditAssessmentProvidersOutputDto> output = await _mediator.Send(new CheckFinalUserElegibilityQuery(userId, productTypeId, externalId), token);
        //    return Ok(output);
        //}

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize]
        public async Task<ActionResult<bool>> AddProviderAcceptanceCriteria([FromBody] ProviderAcceptanceCriteriaInput request, CancellationToken token)
        {
            bool output = await _mediator.Send(new AddProviderAcceptanceCriteriaCommand(request), token);
            return Ok(output);
        }        
        
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize]
        public async Task<ActionResult<bool>> UpdateProviderAcceptanceCriteria([FromQuery] int id, [FromBody] ProviderAcceptanceCriteriaInput request, CancellationToken token)
        {
            bool output = await _mediator.Send(new UpdateProviderAcceptanceCriteriaCommand(id, request), token);
            return Ok(output);
        }        
        
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize]
        public async Task<ActionResult<bool>> DeleteProviderAcceptanceCriteria([FromQuery] int id, CancellationToken token)
        {
            bool output = await _mediator.Send(new DeleteProviderAcceptanceCriteriaCommand(id), token);
            return Ok(output);
        }

		[HttpGet]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[Route("[action]")]
		[AppAuthorize]
		public async Task<ActionResult<PagingOutput<ProviderAcceptanceCriteriaOutput>>> GetProviderAcceptanceCriteriaList([FromQuery] PagingInput request, CancellationToken token)
		{
			PagingOutput<ProviderAcceptanceCriteriaOutput> output = await _mediator.Send(new GetAllProviderAcceptanceCriteriaQuery(request), token);
			return Ok(output);
		}		
        
        [HttpGet]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[Route("[action]")]
		[AppAuthorize]
		public async Task<ActionResult<ProviderAcceptanceCriteriaOutput>> GetProviderAcceptanceCriteriaById([FromQuery] int id, CancellationToken token)
		{
			ProviderAcceptanceCriteriaOutput output = await _mediator.Send(new GetProviderAcceptanceCriteriaByIdQuery(id), token);
			return Ok(output);
		}
	}
}

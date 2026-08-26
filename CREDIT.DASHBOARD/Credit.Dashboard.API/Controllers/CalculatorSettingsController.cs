using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Credit.Dashboard.API.Filters;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Threading;
using MediatR;
using CREDIT.Application.DTO.Dto.CreditAssessment.Output;
using CREDIT.Application.DTO.Dto.CreditAssessment;
using Credit.Dashboard.Application.Services.CreditAssessments.Commands;
using CREDIT.Core.Dto.NQDI;
using CREDIT.Core.Dto;
using Credit.Dashboard.Application.Services.CreditAssessments.Queries.GetProviderAcceptanceCriteriaById;
using Credit.Dashboard.Application.Services.CreditAssessments.Queries;
using Credit.Dashboard.Application.Services.CreditAssessments.Commands.DeleteProviderAcceptanceCriteria;
using Credit.Dashboard.Application.Services.CalculatorSettings.Queries.GetProviderSettings;
using CREDIT.Core.Dto.NQDI.Provider;

namespace Credit.Dashboard.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [AppAuthorize]
    public class CalculatorSettingsController : Controller
    {
        private readonly IMediator _mediator;

        public CalculatorSettingsController(IMediator mediator)
        {
            _mediator = mediator;
        }
        
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]        
        public async Task<ActionResult<bool>> SaveProviderSettings([FromBody] CalculatorSettingsDto request, CancellationToken token)
        {
            bool output = await _mediator.Send(new SaveProviderSettingsCommand(request), token);
            return Ok(output);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        public async Task<ActionResult<bool>> UpdateProviderSettings([FromBody] CalculatorSettingsDto request, CancellationToken token)
        {
            bool output = await _mediator.Send(new UpdateProviderSettingsCommand(request), token);
            return Ok(output);
        }

        [HttpGet]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[Route("[action]")]		
        public async Task<ActionResult<List<CalculatorSettingsDto>>> GetProviderSettings(CancellationToken token)
        {
            List<CalculatorSettingsDto> output = await _mediator.Send(new GetProviderSettingsQuery(), token);
            return Ok(output);
        }

    }
}

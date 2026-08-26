using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Credit.Dashboard.API.Filters;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Threading;
using MediatR;
using Credit.Dashboard.Application.Services.RacCriteria.Commands.CreateRacCriteria;
using Credit.Dashboard.Application.Services.RacCriteria.Commands.UpdateRacCriteria;
using Credit.Dashboard.Application.Services.RacCriteria.Commands.DeleteRacCriteria;
using Credit.Dashboard.Application.Services.RacCriteria.Commands.ActivateRacCriteria;
using Credit.Dashboard.Application.Services.RacCriteria.Queries.GetRacCriteriaByNationalityAndSector;
using Credit.Dashboard.Application.Services.RacCriteria.Queries.GetAllRacCriteria;
using Credit.Dashboard.Application.Services.RacCriteria.Queries.GetRacCriteriaById;
using Credit.Dashboard.Application.Services.RacCriteria.Queries.GetRacCriteriaVersions;
using CREDIT.Application.DTO.Dto.RacCriteria.Input;
using CREDIT.Application.DTO.Dto.RacCriteria.Output;
using CREDIT.Core.Dto;
using CREDIT.Core.Entities.Providers;

namespace Credit.Dashboard.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [AppAuthorize]
    public class RacCriteriaController : Controller
    {
        private readonly IMediator _mediator;

        public RacCriteriaController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize]
        public async Task<ActionResult<long>> Create([FromBody] RacCriteriaInput request, CancellationToken token)
        {
            long output = await _mediator.Send(new CreateRacCriteriaCommand(request), token);
            return Ok(output);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize]
        public async Task<ActionResult<bool>> Update([FromQuery] long id, [FromBody] RacCriteriaInput request, CancellationToken token)
        {
            bool output = await _mediator.Send(new UpdateRacCriteriaCommand(id, request), token);
            return Ok(output);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize]
        public async Task<ActionResult<bool>> Delete([FromQuery] long id, CancellationToken token)
        {
            bool output = await _mediator.Send(new DeleteRacCriteriaCommand(id), token);
            return Ok(output);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize]
        public async Task<ActionResult<bool>> Activate([FromQuery] long id, CancellationToken token)
        {
            bool output = await _mediator.Send(new ActivateRacCriteriaCommand(id), token);
            return Ok(output);
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize]
        public async Task<ActionResult<RacCriteriaOutput>> GetByNationalityAndSector([FromQuery] int jobSectorId, [FromQuery] bool isSaudi, [FromQuery] int productTypeId, CancellationToken token)
        {
            RacCriteriaOutput output = await _mediator.Send(new GetRacCriteriaByNationalityAndSectorQuery(jobSectorId, isSaudi, productTypeId), token);
            return Ok(output);
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize]
        public async Task<ActionResult<PagingOutput<RacCriteriaListOutput>>> GetAll([FromQuery] int pageNumber, [FromQuery] int pageSize, CancellationToken token)
        {
            PagingOutput<RacCriteriaListOutput> output = await _mediator.Send(new GetAllRacCriteriaQuery(pageNumber, pageSize), token);
            return Ok(output);
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize]
        public async Task<ActionResult<RacCriteriaOutput>> GetById([FromQuery] long id, CancellationToken token)
        {
            RacCriteriaOutput output = await _mediator.Send(new GetRacCriteriaByIdQuery(id), token);
            return Ok(output);
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize]
        public async Task<ActionResult<List<RacCriteriaVersion>>> GetVersions([FromQuery] long racCriteriaId, CancellationToken token)
        {
            List<RacCriteriaVersion> output = await _mediator.Send(new GetRacCriteriaVersionsQuery(racCriteriaId), token);
            return Ok(output);
        }
    }
}

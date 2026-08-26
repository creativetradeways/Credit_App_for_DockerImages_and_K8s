using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using CREDIT.Application.DTO.Dto.Providers.Output;
using Credit.Dashboard.API.Filters;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Threading;
using MediatR;
using Credit.Dashboard.Application.Services.Providers.Queries.GetProviderList;
using Credit.Dashboard.Application.Reports.Queries.NewRequests;
using CREDIT.Application.DTO.Dto.Approval.Output;

namespace Credit.Dashboard.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [AppAuthorize]    
    public class ReportsController : Controller
    {
        private readonly IMediator _mediator;

        public ReportsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("GetNewRequests/{productTypeId}/{providerId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]      
        public async Task<ActionResult<List<RequestsOutputDTO>>> GetNewRequests(
            int? productTypeId,
            int? providerId, 
            CancellationToken token)
        {
            List<RequestsOutputDTO> output = await _mediator.Send(
                new NewRequestsQuery
                {
                    ProductTypeId = productTypeId,
                    ProviderId = providerId,
                },
                token);

            return Ok(output);
        }

        [HttpGet("GetDoneRequests/{productTypeId}/{providerId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<RequestsOutputDTO>>> GetDoneRequests(
            int? productTypeId,
            int? providerId,
            CancellationToken token)
        {
            List<RequestsOutputDTO> output = await _mediator.Send(
                new DoneRequestsQuery
                {
                    ProductTypeId = productTypeId,
                    ProviderId = providerId,
                },
                token);

            return Ok(output);
        }

        [HttpGet("GetCanceledRequests/{productTypeId}/{providerId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<RequestsOutputDTO>>> GetCanceledRequests(
          int? productTypeId,
          int? providerId,
          CancellationToken token)
        {
            List<RequestsOutputDTO> output = await _mediator.Send(
                new CanceledRequestsQuery
                {
                    ProductTypeId = productTypeId,
                    ProviderId = providerId,
                },
                token);

            return Ok(output);
        }
    }
}

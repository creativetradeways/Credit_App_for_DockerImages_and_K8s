using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using CREDIT.PropertyLoan.API.Filters;
using CREDIT.PropertyLoan.Application.Services.Providers.Queries.GetProviderList;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Application.DTO.Dto.Providers.Output;

namespace CREDIT.PropertyLoan.API.Controllers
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
        [AppAuthorize]
        public async Task<ActionResult<List<GetProviderListOutputDto>>> GetProviderList(CancellationToken token)
        {
            List<GetProviderListOutputDto> output = await _mediator.Send(new GetProviderListQuery(), token);
            return Ok(output);
        }
    }
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using CREDIT.PersonalLoan.API.Filters;
using CREDIT.PersonalLoan.Application.Services.UseCases;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Threading;
using MediatR;
using CREDIT.PersonalLoan.Application.Services.Providers.Queries.GetProviderList;
using CREDIT.Application.DTO.Dto.Providers.Output;

namespace CREDIT.PersonalLoan.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [AppAuthorize]
    public class ProviderController : Controller
    {
        private readonly IMediator _mediator;

        public ProviderController(IMediator  mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize]
        public async Task<ActionResult<List<GetProviderListOutputDto>>> GetProviderList(  CancellationToken token)
        {
            List<GetProviderListOutputDto> output = await _mediator.Send(new GetProviderListQuery(),token);
            return Ok(output);
        }
    }
}

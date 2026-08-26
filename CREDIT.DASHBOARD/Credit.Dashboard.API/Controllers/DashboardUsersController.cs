using Credit.Dashboard.API.Filters;
using Credit.Dashboard.Application.Services.Requests.Commands;
using Credit.Dashboard.Application.Services.Users.Command;
using Credit.Dashboard.Application.Services.Users.Queries;
using CREDIT.Application.DTO.Dto.AssignRequestToUser.Input;
using CREDIT.Application.DTO.Dto.Users.Output;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Credit.Dashboard.API.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	[AppAuthorize]
	public class DashboardUsersController : Controller
	{
		private readonly IMediator _mediator;

		public DashboardUsersController(IMediator mediator)
		{
			_mediator = mediator;
		}

		[HttpGet]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[Route("[action]")]
		[AppAuthorize]
		public async Task<ActionResult<List<ProviderUsersOutputDto>>> GetProviderUsers(CancellationToken token)
		{
			List<ProviderUsersOutputDto> output = await _mediator.Send(new GetProviderUsersQuery(), token);
			return Ok(output);
		}
		[HttpGet]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[Route("[action]")]
		[AppAuthorize]
		public async Task<ActionResult<List<ProviderUsersOutputDto>>> GetProviderUsersExceptAdmin(CancellationToken token)
		{
			List<ProviderUsersOutputDto> output = await _mediator.Send(new GetProviderUsersExceptAdminQuery(), token);
			return Ok(output);
		}
		[HttpGet]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[Route("[action]")]
		[AppAuthorize]
		public async Task<ActionResult<ProviderUsersOutputDto>> GetLoggedInUserDetails(CancellationToken token)
		{
			ProviderUsersOutputDto output = await _mediator.Send(new GetLoggedInUserDetailsQuery(), token);
			return Ok(output);
		}


        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize]
        public async Task<ActionResult<bool>> ChangeUserStatus([FromBody] UpdateProviderUserStatus request, CancellationToken token)
        {
            bool output = await _mediator.Send(new UpdateProviderUserStatusQuery(request), token);
            return Ok(output);
        }
    }
}

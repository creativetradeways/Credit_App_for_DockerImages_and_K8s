using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Credit.Dashboard.API.Filters;
using Credit.Dashboard.Application.Services.Requests;
using Credit.Dashboard.Application.Services.Requests.Commands;
using Credit.Dashboard.Application.Services.Requests.Queries.DownloadQuotationFile;
using Credit.Dashboard.Application.Services.Users.Queries;
using CREDIT.Application.DTO.Dto.AssignRequestToUser.Input;
using CREDIT.Application.DTO.Dto.UpdateRequestStatus.Input;
using CREDIT.Core.Dto;
using CREDIT.Core.Dto.NQDI;
using CREDIT.Core.Entities.Dto;
using CREDIT.Integration.Core.Entities.Integeration.Dakhlee;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Credit.Dashboard.API.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	[AppAuthorize]

	public class RequestsController : Controller
	{
		private readonly IMediator _mediator;

		public RequestsController(IMediator mediator)
		{
			_mediator = mediator;
		}

		[HttpGet]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[Route("[action]")]
		[AppAuthorize]
		public async Task<ActionResult<PagingOutput<ApprovementQueueDTO>>> GetRequestsList([FromQuery] PagingInput request, CancellationToken token)
		{
			PagingOutput<ApprovementQueueDTO> output = await _mediator.Send(new GetRequestsListQuery(request), token);
			return Ok(output);
		}

		[HttpGet]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[Route("[action]")]
		[AppAuthorize]
		public async Task<ActionResult<ApprovementQueueDTO>> GetRequestsByReferenceId([FromQuery] string referenceId, [FromQuery] PagingInput request, CancellationToken token)
		{
			ApprovementQueueDTO output = await _mediator.Send(new GetRequestDetailsQuery(request, referenceId), token);
			return Ok(output);
		}

		[HttpGet]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[Route("[action]")]
		[AppAuthorize]
		public async Task<ActionResult<DakhleeClient>> GetUserFinancialDetails([FromQuery] string clientid, CancellationToken token)
		{
			DakhleeClient output = await _mediator.Send(new GetUserFinancialsDetailsQuery(clientid), token);
			return Ok(output);
		}

		[HttpPost]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[Route("[action]")]
		[AppAuthorize]
		public async Task<ActionResult<bool>> UpdateRequestStatus([FromBody] UpdateRequestStatusInput request, CancellationToken token)
		{
			bool output = await _mediator.Send(new UpdateRequestStatusCommand(request), token);
			return Ok(output);
		}
		[HttpPost]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[Route("[action]")]
		[AppAuthorize]
		public async Task<ActionResult<bool>> AssginedRequestToUser([FromBody] AssignRequestToUserInput request, CancellationToken token)
		{
			bool output = await _mediator.Send(new AssignRequestToUserCommand(request), token);
			return Ok(output);
		}

        [HttpGet, DisableRequestSizeLimit]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        public async Task<FileStreamResult> Download([FromQuery] string fileUrl, CancellationToken token)
        {
            var result = await _mediator.Send(new DownloadQuotationFileQuery(fileUrl), token);
            return File(result.Item1, result.Item2, result.Item3);
        }


    }
}

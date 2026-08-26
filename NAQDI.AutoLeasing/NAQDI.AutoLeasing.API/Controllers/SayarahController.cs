using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using CREDIT.AutoLeasing.API.Filters;
using CREDIT.Core.Dto.Integraion;
using CREDIT.Core.Dto.Integraion.Sayarah;
using CREDIT.Core.Inegration.Sayarah;
using CREDIT.AutoLeasing.Application.Services.UseCases;
using CREDIT.Infrastructure.Integration.Sayarah;
using System.Threading.Tasks;
using System.Threading;
using MediatR;
using CREDIT.AutoLeasing.Application.Services.Sayarah.Commands.UpdateSayarahQuotation;
using CREDIT.Application.DTO.Dto.Sayarah.Input;
using CREDIT.Application.DTO.Dto.Sayarah.Output;

namespace CREDIT.AutoLeasing.API.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	[AppAuthorize]
	public class SayarahController : ControllerBase
	{
		private readonly ISayarahInegrationService _sayarahInegrationService;
		private readonly IMediator _mediator;
		public SayarahController(ISayarahInegrationService sayarahInegrationService,
            IMediator  mediator)
		{
			_sayarahInegrationService = sayarahInegrationService;
			_mediator = mediator;
		}


		[HttpPost]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[Route("[action]")]
		[AppAuthorize]
		public async Task<ActionResult<GetSayarahQuotationOutputDto>> GetSayarahQuotation(GetSayarahQuotationInputDto model, CancellationToken token)
        {
			//GetSayarahQuotationOutput output = await _sayarahInegrationService.GetSayarahQuotation(model);
			return Ok();
		}

		[HttpPost]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[Route("[action]")]
		[AppAuthorize]
		public async Task<ActionResult<CarInformationResponseDto>> UpdateSayarahQuotation(UpdateSayarahQuotationRequestDto model, CancellationToken token)
        {
			return Ok(await _mediator.Send(new UpdateSayarahQuotationCommand(model),token));
		}

	}
}

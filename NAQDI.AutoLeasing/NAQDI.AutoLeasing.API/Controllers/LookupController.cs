using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using CREDIT.AutoLeasing.API.Filters;
//using CREDIT.Core.Entities.CREDIT.Lookups.Vehicle;
using System.Threading;
using CREDIT.Core.Global;
using CREDIT.Application.Lookups.Queries;
using MediatR;
using CREDIT.Application.DTO.Dto.Lookup.Output;

namespace CREDIT.AutoLeasing.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [AppAuthorize]
    public class LookupController : ControllerBase
    {     
        private readonly GlobalInfo _globalInfo;    
		private readonly IMediator _mediator;

		public LookupController(
			GlobalInfo globalInfo,
			IMediator mediator)
		{
			_globalInfo = globalInfo;
			_mediator = mediator;
		}

		[HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        public async Task<ActionResult<List<GetJobSectorOutputDto>>> GetJobSector(CancellationToken token)
        {
			return Ok(await _mediator.Send(new GetJobSectorQuery(_globalInfo.UserId), token));
		}

		[HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]        
        public async Task<ActionResult<List<GetDwellingTypeOutputDto>>> GetDwellingType(CancellationToken token)
        {
			return Ok(await _mediator.Send(new GetDwellingTypeQuery(), token));
		}

		[HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]        
        public async Task<ActionResult<List<GetVehicleMakerOutputDto>>> GetVehicleMaker(CancellationToken token)
        {
			return Ok(await _mediator.Send(new GetVehicleMakerQuery(), token));
		}

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        public async Task<ActionResult<List<GetVehicleSupplierOutputDto>>> GetVehicleSupplier(CancellationToken token)
        {
            return Ok(await _mediator.Send(new GetVehicleSupplierQuery(), token));
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        public async Task<ActionResult<List<GetVehicleMarketPlaceOutputDto>>> GetVehicleMarketPlace(CancellationToken token)
        {
            return Ok(await _mediator.Send(new GetVehicleMarketPlaceQuery(), token));
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]        
        public async Task<ActionResult<List<GetVehicleModelOutputDto>>> GetVehicleModel(CancellationToken token)
        {
			return Ok(await _mediator.Send(new GetVehicleModelQuery(), token));
		}

		[HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]        
        public async Task<ActionResult<List<GetMilitaryJobTitleOutputDto>>> GetMilitaryJobTitle(CancellationToken token)
        {
			return Ok(await _mediator.Send(new GetMilitaryJobTitleQuery(), token));
		}

		[HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
		public async Task<ActionResult<List<GetForbiddenCountriesOutputDto>>> GetCountries(CancellationToken token)
		{
			return Ok(await _mediator.Send(new GetCountriesQuery(), token));

		}

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        public async Task<ActionResult<List<GetForbiddenCountriesOutputDto>>> GetSocialStatus(CancellationToken token)
        {
            return Ok(await _mediator.Send(new GetSocialStatusQuery(), token));
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        public async Task<ActionResult<List<GetForbiddenCountriesOutputDto>>> GetEducation(CancellationToken token)
        {
            return Ok(await _mediator.Send(new GetEducationQuery(), token));
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        public async Task<ActionResult<List<GetForbiddenCountriesOutputDto>>> GetResidentialType(CancellationToken token)
        {
            return Ok(await _mediator.Send(new GetResidentialTypeQuery(), token));
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        public async Task<ActionResult<List<GetForbiddenCountriesOutputDto>>> GetSecondaryIncomeType(CancellationToken token)
        {
            return Ok(await _mediator.Send(new GetSecondaryIncomeTypeQuery(), token));
        }
    }
}

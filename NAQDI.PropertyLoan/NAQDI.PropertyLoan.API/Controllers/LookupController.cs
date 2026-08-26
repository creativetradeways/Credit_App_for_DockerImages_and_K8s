using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using CREDIT.PropertyLoan.API.Filters;
using System.Threading;
using CREDIT.Core.Global;
using MediatR;
using CREDIT.Application.Lookups.Queries;
using CREDIT.Application.DTO.Dto.Lookup.Output;

namespace CREDIT.PropertyLoan.API.Controllers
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
        public async Task<ActionResult<GetPropertyLoansProductOutputDto>> GetPropertyLoansProduct(CancellationToken token)
        {
			return Ok(await _mediator.Send(new GetPropertyLoansProductQuery(), token));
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
        public async Task<ActionResult<List<CityOutputDto>>> GetCity(CancellationToken token)
        {
			return Ok(await _mediator.Send(new GetCityQuery(), token));
		}

		[HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        public async Task<ActionResult<List<PropertyTypeOutputDto>>> GetPropertyType(CancellationToken token)
        {
			return Ok(await _mediator.Send(new GetPropertyTypeQuery(), token));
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

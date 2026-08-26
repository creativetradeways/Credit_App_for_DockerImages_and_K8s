using CREDIT.Application.DTO.Dto.Lookup.Output;
using CREDIT.Application.DTO.Dto.Users.Output;
using CREDIT.Application.Lookups.Queries;
using CREDIT.Core.Global;
using CREDIT.PersonalLoan.API.Filters;
using CREDIT.PersonalLoan.Application.Services.Profile.Queries.ApplicationVersion.Command;
using CREDIT.PersonalLoan.Application.Services.Profile.Queries.ApplicationVersion.Queries;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.PersonalLoan.API.Controllers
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
			return Ok(await _mediator.Send(new GetJobSectorQuery(""), token));
		}

		[HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]        
        public async Task<ActionResult<GetPersonalLoansProductOutputDto>> GetPersonalLoansProduct(CancellationToken token)
        {
			return Ok(await _mediator.Send(new GetPersonalLoansProductQuery(token), token));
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

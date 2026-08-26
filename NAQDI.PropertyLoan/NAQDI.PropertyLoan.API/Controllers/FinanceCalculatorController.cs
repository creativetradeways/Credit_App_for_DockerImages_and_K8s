using CREDIT.Application.Calculators.BasicCalculator.Model;
using CREDIT.Application.Calculators.BasicCalculator.Services;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace CREDIT.PropertyLoan.API.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class FinanceCalculatorController : Controller
	{
		private readonly IMediator _mediator;
		public FinanceCalculatorController(IMediator mediator)
		{
			_mediator = mediator;
		}

		[HttpPost]
		[Route("[action]")]
		public async Task<ActionResult<FinanceCalculatorOutput>> Calculate([FromBody] FinanceCalculatorInput input)
		{
			var result = await _mediator.Send(new GetFinanceCalculationQuery(input));
			return Ok(result);

		}
	}
}

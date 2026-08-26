using CREDIT.Application.Calculators.BasicCalculator.Model;
using MediatR;

namespace CREDIT.Application.Calculators.BasicCalculator.Services
{
	public class GetFinanceCalculationQuery : IRequest<FinanceCalculatorOutput>
	{
		public FinanceCalculatorInput Input { get; }

		public GetFinanceCalculationQuery(FinanceCalculatorInput input)
		{
			Input = input ?? throw new ArgumentNullException(nameof(input));
		}
	}
}

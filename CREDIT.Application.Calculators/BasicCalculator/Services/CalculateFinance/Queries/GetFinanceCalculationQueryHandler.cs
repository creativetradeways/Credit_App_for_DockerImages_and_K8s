using CREDIT.Application.Calculators.BasicCalculator.Model;
using CREDIT.Core.Enum;
using CREDIT.Core.Global;
using MediatR;

namespace CREDIT.Application.Calculators.BasicCalculator.Services
{
	public class GetFinanceCalculationQueryHandler : IRequestHandler<GetFinanceCalculationQuery, FinanceCalculatorOutput>
	{
		private readonly FinanceCalculatorService _calculatorService;

		public GetFinanceCalculationQueryHandler(FinanceCalculatorService calculatorService)
		{
			_calculatorService = calculatorService ?? throw new ArgumentNullException(nameof(calculatorService));
		}

		public async Task<FinanceCalculatorOutput> Handle(GetFinanceCalculationQuery request, CancellationToken cancellationToken)
		{
			if (request?.Input == null)
				throw new AppException("Input is required");

			switch (request.Input.ProductType)
			{
				case ProductTypeEnum.AutoLeasing:
					if (request.Input.CarValue == null || request.Input.DownPayment == null)
						throw new AppException("CarValue and DownPayment are required for Auto Leasing");
					break;
				case ProductTypeEnum.PropertyLoan:
					if (request.Input.HasMortgageLoan == null || request.Input.HouseValue == null)
						throw new AppException("HasMortgageLoan and HouseValue is required for Property Loan");
					break;
				case ProductTypeEnum.PersonalLoan:
					// No extra validation needed
					break;
				default:
					throw new AppException("Invalid product type");
			}

			var result = _calculatorService.CalculateFullOutput(request.Input);
			if (result == null)
				throw new AppException("Calculation failed, no output returned.");
			
			return result;
		}
	}
}

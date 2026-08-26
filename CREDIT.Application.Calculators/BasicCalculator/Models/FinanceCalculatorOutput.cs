
using static Nest.JoinField;

namespace CREDIT.Application.Calculators.BasicCalculator.Model
{
	public class FinanceCalculatorOutput
	{
		public string FixedRate { get; set; }
		public string ProductLimit { get; set; }
		public string ProfitAmount { get; set; }
		public string GrossAmount { get; set; }
		public string MonthlyInstallment { get; set; }
		public string EffectiveRate { get; set; }
		public string Apr { get; set; }
		public string DownPaymentPercentage { get; set; }
		public string? BalloonPayment { get; set; } // For Auto Lease
    }
}

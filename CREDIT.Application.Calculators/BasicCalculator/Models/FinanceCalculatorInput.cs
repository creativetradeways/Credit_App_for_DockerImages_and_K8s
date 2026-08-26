
using CREDIT.Core.Enum;

namespace CREDIT.Application.Calculators.BasicCalculator.Model
{
	public class FinanceCalculatorInput
	{
		public ProductTypeEnum ProductType { get; set; } 
		public decimal NetSalary { get; set; }
		public int TenureInMonths { get; set; }
		public JobSectorEnum EmployerClassification { get; set; }
		public decimal? CarValue { get; set; } // For Auto Lease
        public decimal? HouseValue { get; set; } // For Mortgage Lease
        public decimal? DownPayment { get; set; } // For Mortgage and Auto Lease
        public bool HasMortgageLoan { get; set; } // For Mortgage
	}
}

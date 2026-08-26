using System.ComponentModel.DataAnnotations;

namespace CREDIT.Application.DTO.Dto.RacCriteria.Input
{
    public class MaxFinanceAmountRuleInput
    {
        [Required(ErrorMessage = "Salary From is required")]
        public decimal? SalaryFrom { get; set; }

        [Required(ErrorMessage = "Salary To is required")]
        public decimal? SalaryTo { get; set; }

        [Required(ErrorMessage = "Amount Formula is required")]
        [StringLength(500)]
        public string AmountFormula { get; set; } // e.g., "Basic * 3", "Basic * 2.5", "50000"
    }
}

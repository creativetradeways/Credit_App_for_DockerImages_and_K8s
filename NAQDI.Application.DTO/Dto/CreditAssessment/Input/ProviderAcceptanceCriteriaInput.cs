
using Credit.Shared.Attributes;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CREDIT.Application.DTO.Dto.CreditAssessment.Input
{
	public class ProviderAcceptanceCriteriaInput
	{
		[StringValidation]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Name Ar Is Required")]
        public string NameAr { get; set; }

        [StringValidation]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Name En Is Required")]
        public string NameEn { get; set; }

		public int? ProductTypeId { get; set; }
		public int? ClientIdTypeId { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Min Loan Amount Is Required")]
        public decimal? MinLoanAmount { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Max Loan Amount Is Required")]
        public decimal? MaxLoanAmount { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Min Salary Is Required")]
        public decimal? MinSalary { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Min Financing Period in Months Is Required")]
        public int? MinFinancingPeriodMonths { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Max Financing Period in Months Is Required")]
        public int? MaxFinancingPeriodMonths { get; set; }
		public decimal? DPR { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Min Age Years Is Required")]
        public int? MinAgeYears { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Max Age Years Is Required")]
        public int? MaxAgeYears { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Min Working Months Is Required")]
        public int? MinWorkingMonths { get; set; }

        //[Required(AllowEmptyStrings = false, ErrorMessage = "Min Simah Score Is Required")]
        //public int? MinSimahScore { get; set; }
		
		public List<int> CreditAssessmentJobSectorIds { get; set; }

        public List<int> CreditAssessmentMilitaryJobTitleIds { get; set; }

        public bool IsSupportedFinance { get; set; }=false;
        public bool IsEmployerAccreditedWithBank { get; set; }=false;
    }
}

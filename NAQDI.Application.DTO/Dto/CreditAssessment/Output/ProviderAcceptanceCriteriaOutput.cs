using System.Collections.Generic;

namespace CREDIT.Application.DTO.Dto.CreditAssessment.Output
{
	public class ProviderAcceptanceCriteriaOutput
	{
		public long id {  get; set; }
		public string NameAr { get; set; }
		public string NameEn { get; set; }
		public string ProviderName { get; set; }
		public string ProductType { get; set; }
        public int ProductTypeId { get; set; }

        public string ClientIdType { get; set; }
        public int ClientIdTypeId { get; set; }

        public decimal? MinLoanAmount { get; set; }
		public decimal? MaxLoanAmount { get; set; }
		public decimal? MinSalary { get; set; }
		public int? MinFinancingPeriodMonths { get; set; }
		public int? MaxFinancingPeriodMonths { get; set; }
		public decimal? DPR { get; set; }
		public int? MinAgeYears { get; set; }
		public int? MaxAgeYears { get; set; }
		public int? MinWorkingMonths { get; set; }
		public int? MinSimahScore { get; set; }
		public List<string> CreditAssessmentJobSectorIds { get; set; }
		public List<string> CreditAssessmentJobSectorIdList { get; set; }
        public List<string> CreditAssessmentMilitaryJobTitleIds { get; set; } 
        public List<string> CreditAssessmentMilitaryJobTitleIdList { get; set; }
        public bool IsSupportedFinance { get; set; }
        public bool IsEmployerAccreditedWithBank { get; set; }
    }
}

using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CREDIT.Application.DTO.Dto.RacCriteria.Input
{
    public class RacCriteriaInput
    {
        [Required(ErrorMessage = "Provider Id is required")]
        public long? ProviderId { get; set; }

        [Required(ErrorMessage = "Job Sector Id is required")]
        public int? JobSectorId { get; set; }

        [Required(ErrorMessage = "Is Saudi is required")]
        public bool? IsSaudi { get; set; }

        [Required(ErrorMessage = "Product Type Id is required")]
        public int? ProductTypeId { get; set; }

        // Employment Criteria
        public int? LengthOfServiceMonths { get; set; }
        public decimal? MinSalary { get; set; }
        public decimal? BasicToGrossPercentage { get; set; }

        // Max Finance Amount Rules
        public List<MaxFinanceAmountRuleInput> MaxFinanceAmountRules { get; set; }

        // Delinquency Rules
        public List<DelinquencyRuleInput> DelinquencyRules { get; set; }

        // Cheques (Returned Cheques)
        public bool? ChequesAllowed { get; set; }
        public int? MaxReturnedChequesAllowed { get; set; }

        // Court Cases
        public bool? CourtCasesAllowed { get; set; }
        public int? MaxActiveCourtCases { get; set; }

        // Write-off
        public decimal? WriteOffAmount { get; set; }

        // Credit Score
        public int? MinCreditScore { get; set; }
        public int? MilitaryRankCode { get; set; } = 0;
    }
}

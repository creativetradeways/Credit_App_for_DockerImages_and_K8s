using System.Collections.Generic;

namespace CREDIT.Application.DTO.Dto.RacCriteria.Output
{
    public class RacCriteriaOutput
    {
        public long Id { get; set; }
        public long ProviderId { get; set; }
        public string ProviderName { get; set; }
        public int JobSectorId { get; set; }
        public string JobSectorName { get; set; }
        public bool IsSaudi { get; set; }
        public int ProductTypeId { get; set; }
        public string ProductTypeName { get; set; }

        // Employment Criteria
        public int? LengthOfServiceMonths { get; set; }
        public decimal? MinSalary { get; set; }
        public decimal? BasicToGrossPercentage { get; set; }

        // Max Finance Amount Rules
        public List<MaxFinanceAmountRuleOutput> MaxFinanceAmountRules { get; set; }

        // Delinquency Rules
        public List<DelinquencyRuleOutput> DelinquencyRules { get; set; }

        // Cheques (Returned Cheques)
        public bool ChequesAllowed { get; set; }
        public int? MaxReturnedChequesAllowed { get; set; }

        // Court Cases
        public bool CourtCasesAllowed { get; set; }
        public int? MaxActiveCourtCases { get; set; }

        // Write-off
        public decimal? WriteOffAmount { get; set; }

        // Credit Score
        public int? MinCreditScore { get; set; }

        // Version tracking
        public int Version { get; set; }
        public int MilitaryJobTitleId { get; set; }
        public bool IsActive { get; set; }
    }
}

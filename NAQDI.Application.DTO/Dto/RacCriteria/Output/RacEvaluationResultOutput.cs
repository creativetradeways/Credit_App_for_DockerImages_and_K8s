using System;
using System.Collections.Generic;

namespace CREDIT.Application.DTO.Dto.RacCriteria.Output
{
    public class RacEvaluationResultOutput
    {
        public bool IsEligible { get; set; }
        public long RacCriteriaId { get; set; }
        public long ProviderId { get; set; }
        public string ProviderName { get; set; }

        // Individual criterion flags
        public bool MinSalaryAccepted { get; set; }
        public bool LengthOfServiceAccepted { get; set; }
        public bool BasicToGrossAccepted { get; set; }
        public bool SimahScoreAccepted { get; set; }
        public bool ChequesAccepted { get; set; }
        public bool CourtCasesAccepted { get; set; }
        public bool WriteOffAccepted { get; set; }
        public bool MaxFinanceAmountAccepted { get; set; }
        public bool DelinquencyRulesAccepted { get; set; }

        // Calculated values
        public decimal? MaxFinanceAmount { get; set; }

        // Detailed evaluation results (JSON)
        public string EvaluationDetails { get; set; }

        public DateTime EvaluatedDate { get; set; }
    }
}

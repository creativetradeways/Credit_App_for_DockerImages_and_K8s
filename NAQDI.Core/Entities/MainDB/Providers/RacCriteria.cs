using CREDIT.Core.Entities.Base;
using CREDIT.Core.Entities.Lookups;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CREDIT.Core.Entities.Providers
{
    [Table(nameof(RacCriteria), Schema = "Prv")]
    public class RacCriteria : FullAuditEntity
    {
        [ForeignKey(nameof(Provider))]
        public long ProviderId { get; set; }
        public virtual Provider Provider { get; set; }

        [ForeignKey(nameof(JobSector))]
        public int JobSectorId { get; set; }
        public virtual JobSector JobSector { get; set; }

        public bool IsSaudi { get; set; } // true = Saudi, false = Expats/Non-Saudi

        [ForeignKey(nameof(ProductType))]
        public int ProductTypeId { get; set; }
        public virtual ProductType ProductType { get; set; }

        // Employment Criteria
        public int? LengthOfServiceMonths { get; set; }
        public decimal? MinSalary { get; set; }
        public decimal? BasicToGrossPercentage { get; set; }

        // Max Finance Amount Rules (stored as JSON)
        [Column(TypeName = "nvarchar(max)")]
        public string MaxFinanceAmountRules { get; set; } // JSON structure for tiered rules

        // Delinquency Rules (stored as JSON)
        [Column(TypeName = "nvarchar(max)")]
        public string DelinquencyRules { get; set; } // JSON structure for delinquency rules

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
        public int Version { get; set; } = 1;
        public bool IsActive { get; set; } = true;

        [ForeignKey(nameof(MilitaryJobTitle))]
        public int MilitaryJobTitleId { get; set; }
        public virtual MilitaryJobTitle MilitaryJobTitle { get; set; }

        // Navigation property for version history
        public virtual ICollection<RacCriteriaVersion> RacCriteriaVersions { get; set; }
    }
}

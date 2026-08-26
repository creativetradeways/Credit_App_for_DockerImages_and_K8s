using CREDIT.Core.Entities.Base;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CREDIT.Core.Entities.Providers
{
    [Table(nameof(RacCriteriaVersion), Schema = "Prv")]
    public class RacCriteriaVersion : FullAuditEntity
    {
        [ForeignKey(nameof(RacCriteria))]
        public long RacCriteriaId { get; set; }
        public virtual RacCriteria RacCriteria { get; set; }

        public int VersionNumber { get; set; }

        // Full criteria snapshot at time of version (stored as JSON)
        [Column(TypeName = "nvarchar(max)")]
        public string CriteriaSnapshot { get; set; }
    }
}

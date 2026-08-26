using CREDIT.Core.Entities.Base;
using CREDIT.Core.Entities.Lookups;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace CREDIT.Core.Entities.Providers
{
    [Table(nameof(CalculatorSettings), Schema = "Prv")]
    public class CalculatorSettings : FullAuditEntity
    {
        [Index(IsUnique = true)]
        [ForeignKey(nameof(Provider))]
        public long ProviderId { get; set; }
        public virtual Provider Provider { get; set; }
        public decimal Pl_FlatRate { get; set; }
        public decimal Al_FlatRate { get; set; }
        public decimal Ml_FlatRate { get; set; }

        [Index(IsUnique = true)]
        [ForeignKey(nameof(JobSectorId))]
        public long JobSectorId { get; set; }
        public decimal FromSalaryRange { get; set; }
        public decimal ToSalaryRange { get; set; }


        [Index(IsUnique = true)]
        [ForeignKey(nameof(ClientTypeId))]
        public int? ClientTypeId { get; set; }
        public virtual ClientIdType ClientType { get; set; }

        public ICollection<CalculatorSettingsMilitaryJobTitles> CalculatorSettingsMilitaryJobTitles { get; set; }

    }
}
using CREDIT.Core.Entities.Base;
using CREDIT.Core.Entities.Lookups;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace CREDIT.Core.Entities.Providers
{
    [Table(nameof(CreditAssessment), Schema = "Prv")]
    public class CreditAssessment : FullAuditEntity
    {
        public string NameAr { set; get; }

        public string NameEn { set; get; }


        [ForeignKey(nameof(Provider))]
        public long ProviderId { get; set; }
        public virtual Provider Provider { get; set; }


        [ForeignKey(nameof(ProductType))]
        public int ProductTypeId { get; set; }
        public virtual ProductType ProductType { get; set; }


        public bool IsSaudi { get; set; }


        [ForeignKey(nameof(ClientIdType))]
        public int ClientIdTypeId { get; set; }
        public virtual ClientIdType ClientIdType { get; set; }
        public decimal MinSalary { get; set; }
        public int MinFinancingPeriodMonths { get; set; }
        //public decimal DPR { get; set; }
        public int MinAgeYears { get; set; }
        public int MaxAgeYears { get; set; }
        public int MinWorkingMonths { get; set; }
        public ICollection<CreditAssessmentJobSector> CreditAssessmentJobSectors { get; set; }
        public ICollection<CreditAssessmentMilitaryJobTitles> CreditAssessmentMilitaryJobTitles { get; set; }
        public int MaxFinancingPeriodMonths { get; set; }
        public decimal MinLoanAmount { get; set; }
        public decimal MaxLoanAmount { get; set; }
        public int MinSimahScore { get; set; }

        public bool IsSupportedFinance { get; set; } = false;
        public bool IsEmployerAccreditedWithBank { get; set; } = false;

    }
}

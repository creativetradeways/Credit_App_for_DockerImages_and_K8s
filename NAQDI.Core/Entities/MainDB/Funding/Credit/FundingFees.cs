using CREDIT.Core.Entities.Base;
using CREDIT.Core.Entities.Funding;
using CREDIT.Core.Entities.CREDIT.Lookups.Credit;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace CREDIT.Core.Entities.CREDIT.Funding.Credit
{
    [Table(nameof(FundingFees), Schema = "FndCrd")]
    public class FundingFees : FullAuditEntity
    {
        public decimal FeesValue { set; get; } 
        public decimal PercentageValue { get; set; }
        public long FundingResponseId { set; get; }
        [ForeignKey("FundingResponseId")]
        public FundingResponse FundingResponse { set; get; }
        public int FeesTypeId { set; get; }
        [ForeignKey("FeesTypeId")]
        public FeesType FeesType { set; get; }
    }
}

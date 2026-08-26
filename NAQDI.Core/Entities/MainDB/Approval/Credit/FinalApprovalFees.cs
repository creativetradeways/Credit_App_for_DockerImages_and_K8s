using CREDIT.Core.Entities.Approval;
using CREDIT.Core.Entities.Base;
using CREDIT.Core.Entities.CREDIT.Approval.Vehicle;
using CREDIT.Core.Entities.CREDIT.Lookups.Credit;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Core.Entities.CREDIT.Approval.Credit
{
    [Table(nameof(FinalApprovalFees), Schema = "AprvCrd")]
    public class FinalApprovalFees : FullAuditEntity
    {
        public decimal FeesValue { set; get; }
        public decimal PercentageValue { get; set; }
        public long FinalApprovalResponseId { set; get; }
        public FinalApprovalResponse FinalApprovalResponse { set; get; }
        public int FeesTypeId { set; get; }
        public FeesType FeesType { set; get; }
    }
}

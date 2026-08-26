using NAQDI.AutoLeasing.Core.Entities.Base;
using NAQDI.AutoLeasing.Core.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Approval
{
    [Table(nameof(FinalApprovalResponse))]
    public class FinalApprovalResponse : FullAuditEntity
    {
        public string ReferenceId { set; get; }
        public StatusCodeEnum StatusCode { set; get; }
        public string Errors { set; get; }
        public DateTime TimeOfDeposited { set; get; }
        public DateTime DueDate { set; get; }       
        public bool InterestRateType { set; get; } //Is it Fixed interest -> Is it Fixed interest

        [ForeignKey(nameof(FinalApprovalRequest))]
        public long FinalApprovalRequestId { set; get; }
        public FinalApprovalRequest FinalApprovalRequest { set; get; }

    }
}

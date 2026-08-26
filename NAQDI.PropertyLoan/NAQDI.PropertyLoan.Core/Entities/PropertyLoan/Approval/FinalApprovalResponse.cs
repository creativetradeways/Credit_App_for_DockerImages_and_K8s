using NAQDI.Core.Entities.Base;
using NAQDI.Core.Enum;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace NAQDI.Core.Entities.PropertyLoan.Approval
{
    [Table(nameof(FinalApprovalResponse))]
    public class FinalApprovalResponse : FullAuditEntity
    {
        public string ReferenceId { set; get; }
        public StatusCodeEnum StatusCode { set; get; }
        public string Errors { set; get; }
        public string QuotationNo { set; get; }
        public decimal FirstPayment { set; get; }
        public decimal MaxLimitOfFinancing { set; get; }
        public decimal AdminFees { set; get; }
        public DateTime LoanStartDate { set; get; }
        public DateTime LoanEndDate { set; get; }
        public decimal AnnualInterest { set; get; }
        public decimal AmountFinancing { set; get; }
        public decimal TotalAmountFinancing { set; get; }
        public decimal MonthlyPayment { set; get; }
        public decimal ProfitRate { set; get; }
        public long FinancePeriod { set; get; }
        public bool InterestRateType { set; get; } //Is it Fixed interest -> Is it Fixed interest

        [ForeignKey(nameof(FinalApprovalRequest))]
        public long FinalApprovalRequestId { set; get; }
        public FinalApprovalRequest FinalApprovalRequest { set; get; }
    }
}

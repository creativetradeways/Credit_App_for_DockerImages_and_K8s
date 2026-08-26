using CREDIT.Core.Entities.Base;
using CREDIT.Core.Entities.Lookups;
using CREDIT.Core.Entities.CREDIT.Approval.Credit;
using CREDIT.Core.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CREDIT.Core.Entities. Approval
{
    [Table(nameof(FinalApprovalResponse), Schema = "Aprv")]
    public class FinalApprovalResponse : FullAuditEntity
    {
        public string ReferenceId { set; get; }
        public StatusCodeEnum StatusCode { set; get; }
        public string Errors { set; get; }
        public string QuotationNo { set; get; }
        public bool InterestRateType { set; get; } //Is it Fixed interest -> Is it Fixed interest

        [ForeignKey(nameof(FinalApprovalRequest))]
        public long FinalApprovalRequestId { set; get; }
        public FinalApprovalRequest FinalApprovalRequest { set; get; }

        [ForeignKey(nameof(ProductType))]
        public int ProductTypeId { set; get; }
        public ProductType ProductType { set; get; }

        #region Prs
        public DateTime LoanStartDate { set; get; }
        public DateTime LoanEndDate { set; get; }
        public decimal AnnualInterest { set; get; }
        public decimal AmountFinancing { set; get; }
        public decimal TotalAmountFinancing { set; get; }
        public decimal MonthlyPayment { set; get; }
        public decimal ProfitRate { set; get; }
        public long FinancePeriod { set; get; }
        public DateTime FirstPayment { set; get; }
        public decimal MaxLimitOfFinancing { set; get; }
        public decimal AdminFees { set; get; }
        #endregion

        #region Vcl
        public DateTime TimeOfDeposited { set; get; }
        public DateTime DueDate { set; get; }
        #endregion

        #region Prp
        #endregion

        #region Crd

        public ICollection<FinalApprovalFees> CreditCardFees { set; get; }

        #endregion
    }
}

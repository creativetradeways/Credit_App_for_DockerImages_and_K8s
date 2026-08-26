using NAQDI.AutoLeasing.Core.Dto.AutoLeasing.Inquiry.Output;
using NAQDI.AutoLeasing.Core.Dto.Integraion.Funding;
using NAQDI.AutoLeasing.Core.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace NAQDI.AutoLeasing.Core.Dto.AutoLeasing.Funding.Output
{
    public class GetFundingOutput
    {
        public string QuotationNo { get; set; }
        public DateTime QuotationExpiryDate { get; set; }
        public DateTime LoanStartDate { set; get; }
        public DateTime LoanEndDate { set; get; }
        public DateTime FirstPayment { set; get; }
        public decimal DownPayments { set; get; }
        public decimal FinalPayments { set; get; }
        public decimal MaxLimitOfFinancing { set; get; }
        public decimal AdminFees { set; get; }
        public decimal Annualinterest { set; get; }
        public decimal AmountFinancing { set; get; }
        public decimal TotalAmountFinancing { set; get; }
        public decimal MonthlyPayment { set; get; }
        public decimal ProfitRate { set; get; }
        public int FinancePeriod { set; get; }
        public bool InterestRateType { set; get; }
        public bool ThereIsAccount { set; get; }
        public bool SalaryAccount { set; get; }
        public bool RequierdOpenAccount { set; get; }
        public string ReferenceId { get; set; }
        public StatusCodeEnum StatusCode { get; set; }             
        public string Key { set; get; }          
        public long ProviderId { get; set; }
        public List<AttachmentDto> Attachmentfromfinanceprovider { get; set; }
        public List<AttachmentToUploadByClientOutPut> AttachmentToUploadByClient { get; set; }

        public  VehicleDetailOutput  VehicleDetail  { set; get; }
    }
}

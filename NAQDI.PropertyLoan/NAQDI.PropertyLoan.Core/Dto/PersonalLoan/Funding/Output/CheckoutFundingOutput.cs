using NAQDI.Core.Dto.Inquiry.Output;
using NAQDI.Core.Enum;
using System;
using System.ComponentModel.DataAnnotations;

namespace NAQDI.Core.Dto.Funding.Output
{
    public class CheckoutFundingOutput
    {
        public string ReferenceId { get; set; }
        public StatusCodeEnum StatusCode { get; set; }
        public string QuotationNo { get; set; }
        public DateTime QuotationExpiryDate { get; set; }
        public decimal MaxLimitOfFinancing { set; get; }
        public decimal AdminFees { set; get; }
        public DateTime LoanStartDate { set; get; }
        public DateTime LoanEndDate { set; get; }
        public decimal AnnualInterest { set; get; }
        public decimal AmountFinancing { get; set; }
        public decimal TotalAmountFinancing { set; get; }
        public decimal MonthlyPayment { get; set; }
        public decimal ProfitRate { get; set; }
        public int FinancePeriod { get; set; }
        public bool InterestRateType { set; get; }
        public string Key { set; get; }
        public string Iban { get; set; }
        public string FullName { get; set; }
        public bool ThereIsAccount { set; get; }
        public bool SalaryAccount { set; get; }
        public bool RequierdOpenAccount { set; get; }
        public AqarDetailsOutput AqarDetails { set; get; }
        public WatheqDetailsOutput WatheqDetails { set; get; }  
    }
   
}

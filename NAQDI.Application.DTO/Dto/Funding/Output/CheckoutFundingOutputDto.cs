using CREDIT.Application.DTO.Dto.Inquiry.Output;
using CREDIT.Core.Dto.Integraion.Wathq;
using CREDIT.Core.Enum;
using System;
using System.Collections.Generic;

namespace CREDIT.Application.DTO.Dto.Funding.Output
{
    public class CheckoutFundingOutputDto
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

        public bool IsPaymentUsedForRequest { get; set; }



        #region Crd
        public string CreditCardName { set; get; }
        public string CreditCardDescription { set; get; }
        public string CreditCardFeatures { set; get; }
        public int? CreditCardsProductTypeId { set; get; }
        public ICollection<FundingFeesOutputDto> CreditCardFees { set; get; }
        public string Logo { get; set; }
        #endregion



        #region AL
        public int ProductTypeId { get; set; }
        public DateTime FirstPayment { set; get; }
        public decimal DownPayments { set; get; }
        public decimal FinalPayments { set; get; } 
        public VehicleDetailOutputDto VehicleDetail { set; get; }
        public string PDFQuotation { set; get; }
        #endregion

        #region Property
        public AqarDetailsOutputDto AqarDetails { get; set; }
        public WatheqResponseDto WatheqDetails { get; set; }
        #endregion

    }
}

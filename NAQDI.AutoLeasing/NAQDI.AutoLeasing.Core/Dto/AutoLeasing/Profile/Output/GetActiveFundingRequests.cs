using System;

namespace NAQDI.AutoLeasing.Core.Dto.AutoLeasing.Profile.Output
{
    public class GetActiveFundingRequestsOutput
    {
        public string ReferenceId { set; get; }
        public string ExternalId { set; get; }
        public string ProviderName { set; get; }
        public int StatusCode { set; get; }
        public string QuotationNo { set; get; }
        public DateTime QuotationExpiryDate { set; get; }
        public decimal FinalPayments { set; get; }
        public decimal AmountFinancing { set; get; }
        public decimal MonthlyPayment { set; get; }
        public decimal ProfitRate { set; get; }
        public int FinancePeriod { set; get; }
        public bool InterestRateType { set; get; }

    }
}

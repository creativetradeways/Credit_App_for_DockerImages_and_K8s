using CREDIT.Integration.Core.Dto.Integeration.RiyadBank.InPut;

namespace CREDIT.Integration.Core.Dto.Integeration.RiyadBank.OutPut
{
    
    public class RiyadBankAcceptRejectOfferOutPut
    {
        public int Status { get; set; }
        public string Message { get; set; }
        public OfferResponse Response { get; set; }
    }

    public class OfferResponse
    {
        public RiyadBankHeader Header { get; set; }
        public string OfferStatus { get; set; }
        public UpdateOffer UpdateOffer { get; set; }
        public string Message { get; set; }

        // This is for handling error cases
        public List<RiyadBankErrorDetail> Errors { get; set; }
    }
    public class UpdateOffer
    {
        public decimal MonthlyInstallment { get; set; }
        public int FinancePeriodInMonths { get; set; }
        public decimal RepaymentAmount { get; set; }
        public decimal LoanAmount { get; set; }
        public decimal ProfitRate { get; set; }
        public decimal ProfitAmount { get; set; }
        public decimal AdminFees { get; set; }
        public decimal TotalFees { get; set; }
        public decimal TotalFeesApr { get; set; }
        public int OfferValidity { get; set; }
    }

}

namespace CREDIT.Integration.Core.Dto.Integeration.RiyadBank.InPut
{
    public class RiyadBankAcceptRejectOfferInPut
    {
        public RiyadBankHeader Header { get; set; }
        public string DecisionStatus { get; set; }
        public string RejectionReason { get; set; }
        public decimal LoanAmount { get; set; }
        public int LoanPeriod { get; set; }
    }

}

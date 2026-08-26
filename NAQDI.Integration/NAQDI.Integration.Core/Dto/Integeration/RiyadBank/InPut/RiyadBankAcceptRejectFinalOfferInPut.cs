namespace CREDIT.Integration.Core.Dto.Integeration.RiyadBank.InPut
{
    public class RiyadBankAcceptRejectFinalOfferInPut
    {
        public RiyadBankHeader Header { get; set; }
        public string DecisionStatus { get; set; }
        public string RejectionReason { get; set; }
    }
}

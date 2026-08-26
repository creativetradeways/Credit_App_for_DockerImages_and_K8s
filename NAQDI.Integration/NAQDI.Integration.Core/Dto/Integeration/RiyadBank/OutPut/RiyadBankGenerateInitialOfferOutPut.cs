using CREDIT.Integration.Core.Dto.Integeration.RiyadBank.InPut;

namespace CREDIT.Integration.Core.Dto.Integeration.RiyadBank.OutPut
{
    public class RiyadBankGenerateInitialOfferOutPut
    {
        public int Status { get; set; }
        public string Message { get; set; }
        public InitialOfferResponse Response { get; set; }
    }

    public class InitialOfferResponse
    {
        public RiyadBankHeader Header { get; set; }

        // Present in success case
        public string Status { get; set; }
        public InitialOffer InitialOffer { get; set; }
        public string Message { get; set; }

        // Present in failure case
        public List<RiyadBankErrorDetail> Errors { get; set; }
    }

 

    public class InitialOffer
    {
        public string OfferId { get; set; }
        public decimal MaximumEligibilityAmount { get; set; }
        public decimal MinimumEligibilityAmount { get; set; }
        public int MinimumNumberOfInstallments { get; set; }
        public int MaximumNumberOfInstallments { get; set; }
        public int OfferValidity { get; set; }
    }




}

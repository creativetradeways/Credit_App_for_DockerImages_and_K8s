using CREDIT.Integration.Core.Dto.Integeration.RiyadBank.InPut;
using CREDIT.Integration.Core.Dto.Integeration.RiyadBank.OutPut;

namespace CREDIT.Integration.Core.Inegration.ProvidersIntegration.RiyadBank
{
    public interface IRiyadBankWebClient
    {
        Task<RiyadBankGenerateInitialOfferOutPut> GenerateInitialOffer(RiyadBankGenerateInitialOfferInPut generateInitialOfferRequest, CancellationToken token);
        Task<RiyadBankAcceptRejectOfferOutPut> AcceptRejectOffer(string offerID, RiyadBankAcceptRejectOfferInPut acceptRejectOfferRequest, CancellationToken token);
        Task<RiyadBankAcceptRejectFinalOfferOutPut> AcceptRejectFinalOffer(string offerID, RiyadBankAcceptRejectFinalOfferInPut acceptRejectFinalOfferRequest, CancellationToken token);
        Task<RiyadBankValidateIBANOutPut> ValidateRBIBAN(RiyadBankValidateIBANInPut validateIBANRequest, CancellationToken token);
    }
}

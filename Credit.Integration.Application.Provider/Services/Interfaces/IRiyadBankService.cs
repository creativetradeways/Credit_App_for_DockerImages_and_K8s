using CREDIT.Integration.Core.Dto.IDto;
using CREDIT.Integration.Core.Dto.Integeration.RiyadBank.InPut;
using CREDIT.Integration.Core.Dto.Integeration.RiyadBank.OutPut;

namespace CREDIT.Integeration.Application.Providers.Services.Interfaces
{
    public interface IRiyadBankService
    {
        Task<BaseOutput<RiyadBankGenerateInitialOfferOutPut>> GenerateInitialRBOffer(RiyadBankGenerateInitialOfferInPut generatInitialOfferRequestInput, CancellationToken token);
        Task<BaseOutput<RiyadBankAcceptRejectOfferOutPut>> AcceptRejectRBOffer(string OfferID, RiyadBankAcceptRejectOfferInPut acceptRejectOfferRequestInput, CancellationToken token);
        Task<BaseOutput<RiyadBankAcceptRejectFinalOfferOutPut>> AcceptRejectFinalOffer(string offerID, RiyadBankAcceptRejectFinalOfferInPut acceptRejectFinalOfferRequest, CancellationToken token);
        Task<BaseOutput<RiyadBankValidateIBANOutPut>> ValidateRBIBAN(RiyadBankValidateIBANInPut validateRBIBANRequest, CancellationToken token);


    }
}

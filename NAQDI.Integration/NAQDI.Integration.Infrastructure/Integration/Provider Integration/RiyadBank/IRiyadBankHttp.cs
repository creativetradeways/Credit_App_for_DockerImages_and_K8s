
using CREDIT.Integration.Core.Dto.Integeration.HyperPay.OutPut;
using CREDIT.Integration.Core.Dto.Integeration.RiyadBank.InPut;
using CREDIT.Integration.Core.Dto.Integeration.RiyadBank.OutPut;
using Refit;

namespace CREDIT.Integration.Infrastructure.Integration.Provider_Integration.RiyadBank
{
    public interface IRiyadBankHttp
    {
        //    [Post("/offer/initial-offer/{offerId}/decision")]
        //    [Headers("Content-Type: application/json")]
        //    Task<ApiResponse<HyperPayCheckoutResponse>> CreateHyperPayCheckoutAsync(
        //[AliasAs("customSegment")] string customSegment,
        //[Body(BodySerializationMethod.UrlEncoded)] Dictionary<string, string> data,
        //[Header("Authorization")] string authorization);


        [Post("/offer/initial-offer/{offerId}/decision")]
        [Headers("Content-Type: application/json")]
            Task<ApiResponse<RiyadBankAcceptRejectOfferOutPut>> 
            AcceptRejectRBOfferAsync
            (
            [AliasAs("offerId")] string offerId,
            [Body] RiyadBankAcceptRejectOfferInPut request,
            [Header("client_id")] string clientID, [Header("Accept-Language")] string acceptLanguage);
        
        [Post("/offer/final-offer/{offerId}/decision")]
        [Headers("Content-Type: application/json")]
            Task<ApiResponse<RiyadBankAcceptRejectFinalOfferOutPut>> 
            AcceptRejectRBFinalOfferAsync
            (
            [AliasAs("offerId")] string offerId,
            [Body] RiyadBankAcceptRejectFinalOfferInPut request,
            [Header("client_id")] string clientID, [Header("Accept-Language")] string acceptLanguage);
        

        [Post("/offer/initial-offer")]
        [Headers("Content-Type: application/json")]
        Task<ApiResponse<RiyadBankGenerateInitialOfferOutPut>> GenerateInitialRBOfferAsync(
            [Body] RiyadBankGenerateInitialOfferInPut request,
    [Header("client_id")] string clientID, [Header("Accept-Language")] string acceptLanguage);

        [Post("/aux/current/validate-iban")]
        [Headers("Content-Type: application/json")]
        Task<ApiResponse<RiyadBankValidateIBANOutPut>> ValidateRBIBANAsync(
            [Body] RiyadBankValidateIBANInPut request,
     [Header("Accept-Language")] string acceptLanguage);



    }
}

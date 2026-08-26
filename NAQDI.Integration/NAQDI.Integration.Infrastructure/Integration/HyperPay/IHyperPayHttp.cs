using CREDIT.Integration.Core.Dto.Integeration.HyperPay.InPut;
using CREDIT.Integration.Core.Dto.Integeration.HyperPay.OutPut;
using CREDIT.Integration.Core.Dto.Integeration.Simah.OutPut;
using CREDIT.Integration.Core.Dto.Integeration.Yakeen.OutPut;
using Refit;

namespace CREDIT.Integration.Infrastructure.Integration.HyperPay
{
    public interface IHyperPayHttp
    {

        [Post("/v1/checkouts")]
        [Headers("Content-Type: application/x-www-form-urlencoded")]
        Task<ApiResponse<HyperPayCheckoutResponse>> CreateHyperPayCheckoutAsync(
     [Body(BodySerializationMethod.UrlEncoded)] Dictionary<string, string> data,
     [Header("Authorization")] string authorization);


        
        [Get("/v1/checkouts/{checkoutId}/payment?entityId={entityId}")] 
        Task<ApiResponse<PaymentResponseOutput>> GetPaymentStatusAsync(
                                                     
                                                    [Header("Authorization")] string authorization,
                                                    string checkoutId,string entityId);



       

    }
}

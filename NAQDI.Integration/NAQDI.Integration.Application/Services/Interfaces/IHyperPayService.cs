using CREDIT.Integration.Core.Dto.IDto;
using CREDIT.Integration.Core.Dto.Integeration.HyperPay.InPut;
using CREDIT.Integration.Core.Dto.Integeration.HyperPay.OutPut;

namespace CREDIT.Integration.Application.Services.Interfaces
{
    public interface IHyperPayService
    {
        Task<BaseOutput<HyperPayCheckoutResponse>> CreateCheckout(HyperPayCheckoutInPutDTO hyperPayRequestInput, CancellationToken token);
        Task<BaseOutput<HyperPayPaymentStatusOutputDTO>> GetHyperPayPaymentStatus(HyperPayPaymentStatusInputDTO hyperPayPaymentStatusRequestInput, CancellationToken token);
   
    }
}

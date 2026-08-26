using CREDIT.Integration.Core.Dto.Integeration.HyperPay.InPut;
using CREDIT.Integration.Core.Dto.Integeration.HyperPay.OutPut;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Integration.Core.Inegration
{
    public interface IHyperPayWebClient
    {
        Task<HyperPayCheckoutResponse> CreateCheckout(HyperPayCheckoutInPut hyperPayRequest, CancellationToken token);
        Task<PaymentResponseOutput> PaymentStatus(HyperPayPaymentStatusInput hyperPayStatusRequest, CancellationToken token);
    }
}

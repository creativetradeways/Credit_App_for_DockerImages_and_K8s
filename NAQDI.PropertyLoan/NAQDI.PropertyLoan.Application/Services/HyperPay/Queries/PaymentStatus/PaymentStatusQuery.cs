

using CREDIT.Integration.Core.Dto.Integeration.HyperPay.InPut;
using CREDIT.Integration.Core.Dto.Integeration.HyperPay.OutPut;
using MediatR;

namespace CREDIT.PropertyLoan.Application.Services.HyperPay.Queries.PaymentStatus
{
    public record PaymentStatusQuery(HyperPayPaymentStatusInputDTO hyperPayPaymentStatusRequestInput) :IRequest<HyperPayPaymentStatusOutputDTO>
    {
    }
}

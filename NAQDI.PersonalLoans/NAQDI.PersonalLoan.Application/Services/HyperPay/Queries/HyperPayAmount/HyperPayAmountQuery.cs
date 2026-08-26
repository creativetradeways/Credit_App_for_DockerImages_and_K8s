using CREDIT.Integration.Core.Dto.Integeration.HyperPay.InPut;
using CREDIT.Integration.Core.Dto.Integeration.HyperPay.OutPut;
using MediatR;

namespace CREDIT.PersonalLoan.Application.Services.HyperPay.Queries.HyperPayAmount
{
    public record HyperPayAmountQuery(HyperPayAmountInPutDTO input): IRequest<HyperPayAmountOutDTO>
    {
    }
}


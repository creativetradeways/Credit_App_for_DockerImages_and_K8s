using CREDIT.Integration.Core.Dto.Integeration.HyperPay.InPut;
using CREDIT.Integration.Core.Dto.Integeration.HyperPay.OutPut;
using MediatR;


namespace CREDIT.PersonalLoan.Application.Services.HyperPay.Queries.CreateCheckOut
{
   

    public record CreateCheckOutQuery(HyperPayCheckoutInPutDTO input)
  : IRequest<HyperPayCheckoutOutputDTO>
    {
    }
}

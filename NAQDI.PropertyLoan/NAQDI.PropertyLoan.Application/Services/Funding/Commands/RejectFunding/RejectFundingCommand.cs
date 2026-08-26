using MediatR;
using CREDIT.Application.DTO.Dto.Funding.Input;
using CREDIT.Application.DTO.Dto.Funding.Output;


namespace CREDIT.PropertyLoan.Application.Services.Funding.Commands.RejectFunding
{
    public record RejectFundingCommand(RejectFundingInput input)
    : IRequest<RejectFundingOutput>
    {
    }
}

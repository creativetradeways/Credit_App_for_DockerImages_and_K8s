using MediatR;
using CREDIT.Application.DTO.Dto.Funding.Input;
using CREDIT.Application.DTO.Dto.Funding.Output;


namespace CREDIT.PersonalLoan.Application.Services.Funding.Commands.RejectFunding
{
    public record RejectFundingCommand(RejectFundingInput input)
    : IRequest<RejectFundingOutput>
    {
    }
}

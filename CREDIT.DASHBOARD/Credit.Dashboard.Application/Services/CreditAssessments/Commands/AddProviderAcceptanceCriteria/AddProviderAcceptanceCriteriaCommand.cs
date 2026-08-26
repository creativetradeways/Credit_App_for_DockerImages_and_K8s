using CREDIT.Application.DTO.Dto.CreditAssessment.Input;
using MediatR;

namespace Credit.Dashboard.Application.Services.CreditAssessments.Commands
{
	public record AddProviderAcceptanceCriteriaCommand(ProviderAcceptanceCriteriaInput request) : IRequest<bool>
	{
	}
}

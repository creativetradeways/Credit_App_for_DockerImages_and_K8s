using CREDIT.Application.DTO.Dto.CreditAssessment.Input;
using MediatR;

namespace Credit.Dashboard.Application.Services.CreditAssessments.Commands
{
	public record UpdateProviderAcceptanceCriteriaCommand(int id, ProviderAcceptanceCriteriaInput request) : IRequest<bool>
	{
	}
}

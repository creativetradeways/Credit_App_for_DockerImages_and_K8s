using MediatR;

namespace Credit.Dashboard.Application.Services.CreditAssessments.Commands.DeleteProviderAcceptanceCriteria
{
	public record DeleteProviderAcceptanceCriteriaCommand(int id) : IRequest<bool>
	{
	}
}

using CREDIT.Application.DTO.Dto.CreditAssessment.Output;
using MediatR;

namespace Credit.Dashboard.Application.Services.CreditAssessments.Queries.GetProviderAcceptanceCriteriaById
{
	public record GetProviderAcceptanceCriteriaByIdQuery(int id) : IRequest<ProviderAcceptanceCriteriaOutput>
	{
	}
}

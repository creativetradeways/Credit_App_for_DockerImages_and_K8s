using CREDIT.Core.Dto.NQDI;
using CREDIT.Core.Dto;
using MediatR;
using CREDIT.Application.DTO.Dto.CreditAssessment.Output;

namespace Credit.Dashboard.Application.Services.CreditAssessments.Queries
{
	public record GetAllProviderAcceptanceCriteriaQuery(PagingInput request) : IRequest<PagingOutput<ProviderAcceptanceCriteriaOutput>>
	{
	}
}

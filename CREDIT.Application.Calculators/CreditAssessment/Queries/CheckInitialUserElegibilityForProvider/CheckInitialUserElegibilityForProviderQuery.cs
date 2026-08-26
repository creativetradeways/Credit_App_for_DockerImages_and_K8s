using MediatR;
using CREDIT.Application.DTO.Dto.CreditAssessment.Output;

namespace CREDIT.Application.Calculators.CreditAssessment.Queries.CheckInitialUserElegibilityForProvider
{

    public record CheckInitialUserElegibilityForProviderQuery(
        long providerId, string userId, int productTypeId, string externalId, long fundingRequestId) : 
        IRequest<List<CreditAssessmentProvidersOutputDto>>
    {
    }
}

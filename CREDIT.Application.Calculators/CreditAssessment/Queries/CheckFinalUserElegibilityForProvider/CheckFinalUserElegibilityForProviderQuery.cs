using MediatR;
using CREDIT.Application.DTO.Dto.CreditAssessment.Output;

namespace CREDIT.Application.Calculators.CreditAssessment.Queries.CheckFinalUserElegibilityForProvider
{

    public record CheckFinalUserElegibilityForProviderQuery(
        long providerId, string userId, int productTypeId, string externalId, long fundingRequestId) : 
        IRequest<List<CreditAssessmentProvidersOutputDto>>
    {
    }
}

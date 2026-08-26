using MediatR;
using CREDIT.Application.DTO.Dto.RacCriteria.Output;

namespace CREDIT.Application.Calculators.CreditAssessment.Queries.CheckUserElegibilityAgainstRac
{
    public record CheckUserElegibilityAgainstRacQuery(
        long providerId,
        string userId,
        int productTypeId,
        string externalId,
        long fundingRequestId,
        CREDIT.Integration.Core.Entities.Integeration.Simah.SimahClient simahClient,
        CREDIT.Integration.Core.Dto.Integeration.Dakhlee.DakhleeResponseModel dakhleeClient,
        CREDIT.Integration.Core.Dto.Integeration.Yakeen.OutPut.YakeenSaudiOrNonSauidiByNinOutPutDTO yakeenUser,
        CREDIT.Core.Entities.Inquiry.InquiryRequest inquiry) : IRequest<RacEvaluationResultOutput>
    {
    }
}

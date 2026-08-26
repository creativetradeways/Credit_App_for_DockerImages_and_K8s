using CREDIT.Application.DTO.Dto.RacCriteria.Output;
using MediatR;

namespace Credit.Dashboard.Application.Services.RacCriteria.Queries.GetRacCriteriaByNationalityAndSector
{
    public record GetRacCriteriaByNationalityAndSectorQuery(int jobSectorId, bool isSaudi, int productTypeId) : IRequest<RacCriteriaOutput>
    {
    }
}

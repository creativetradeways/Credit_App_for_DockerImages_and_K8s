using CREDIT.Application.DTO.Dto.RacCriteria.Output;
using MediatR;

namespace Credit.Dashboard.Application.Services.RacCriteria.Queries.GetRacCriteriaById
{
    public record GetRacCriteriaByIdQuery(long id) : IRequest<RacCriteriaOutput>
    {
    }
}

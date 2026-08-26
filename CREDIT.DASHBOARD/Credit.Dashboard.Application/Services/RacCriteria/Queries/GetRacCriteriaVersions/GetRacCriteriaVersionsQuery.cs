using CREDIT.Core.Entities.Providers;
using MediatR;
using System.Collections.Generic;

namespace Credit.Dashboard.Application.Services.RacCriteria.Queries.GetRacCriteriaVersions
{
    public record GetRacCriteriaVersionsQuery(long racCriteriaId) : IRequest<List<RacCriteriaVersion>>
    {
    }
}

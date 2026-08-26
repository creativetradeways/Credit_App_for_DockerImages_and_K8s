using CREDIT.Application.DTO.Dto.RacCriteria.Output;
using CREDIT.Core.Dto;
using MediatR;

namespace Credit.Dashboard.Application.Services.RacCriteria.Queries.GetAllRacCriteria
{
    public record GetAllRacCriteriaQuery(int pageNumber, int pageSize) : IRequest<PagingOutput<RacCriteriaListOutput>>
    {
    }
}

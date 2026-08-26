using MediatR;

namespace Credit.Dashboard.Application.Services.RacCriteria.Commands.DeleteRacCriteria
{
    public record DeleteRacCriteriaCommand(long id) : IRequest<bool>
    {
    }
}

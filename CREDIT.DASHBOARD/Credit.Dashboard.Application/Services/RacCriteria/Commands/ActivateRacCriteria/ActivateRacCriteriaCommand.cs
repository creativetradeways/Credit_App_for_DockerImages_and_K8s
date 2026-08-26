using MediatR;

namespace Credit.Dashboard.Application.Services.RacCriteria.Commands.ActivateRacCriteria
{
    public record ActivateRacCriteriaCommand(long id) : IRequest<bool>
    {
    }
}

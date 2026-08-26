using CREDIT.Application.DTO.Dto.RacCriteria.Input;
using MediatR;

namespace Credit.Dashboard.Application.Services.RacCriteria.Commands.UpdateRacCriteria
{
    public record UpdateRacCriteriaCommand(long id, RacCriteriaInput request) : IRequest<bool>
    {
    }
}

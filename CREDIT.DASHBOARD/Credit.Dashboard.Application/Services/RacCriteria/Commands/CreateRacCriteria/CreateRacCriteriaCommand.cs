using CREDIT.Application.DTO.Dto.RacCriteria.Input;
using MediatR;

namespace Credit.Dashboard.Application.Services.RacCriteria.Commands.CreateRacCriteria
{
    public record CreateRacCriteriaCommand(RacCriteriaInput request) : IRequest<long>
    {
    }
}

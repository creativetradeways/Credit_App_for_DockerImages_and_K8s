using CREDIT.Application.DTO.Dto.AssignRequestToUser.Input;
using MediatR;

namespace Credit.Dashboard.Application.Services.Requests.Commands
{
    public record AssignRequestToUserCommand(AssignRequestToUserInput request) : IRequest<bool>
    {

    }
}

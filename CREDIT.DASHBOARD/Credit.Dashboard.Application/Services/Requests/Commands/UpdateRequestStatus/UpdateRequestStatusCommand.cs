using CREDIT.Application.DTO.Dto.UpdateRequestStatus.Input;
using MediatR;

namespace Credit.Dashboard.Application.Services.Requests.Commands
{
    public record UpdateRequestStatusCommand(UpdateRequestStatusInput request) : IRequest<bool>
    {

    }
}

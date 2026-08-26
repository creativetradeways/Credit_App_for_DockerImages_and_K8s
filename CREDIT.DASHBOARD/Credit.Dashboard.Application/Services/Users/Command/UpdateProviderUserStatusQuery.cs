using CREDIT.Application.DTO.Dto.Users.Output;
using MediatR;

namespace Credit.Dashboard.Application.Services.Users.Command
{
    public record UpdateProviderUserStatusQuery(UpdateProviderUserStatus request) : IRequest<bool>
    {

    }
}



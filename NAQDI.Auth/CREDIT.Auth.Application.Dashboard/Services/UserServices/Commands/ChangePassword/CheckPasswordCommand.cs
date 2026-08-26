using CREDIT.Auth.Core.Dto.Authentication.Input;
using MediatR;

namespace CREDIT.Auth.Application.Dashboard.Services.UserServices.Commands.ChangePassword
{
    public record CheckPasswordCommand(ChangePasswordInput request) : IRequest<bool>
    {
    }
}

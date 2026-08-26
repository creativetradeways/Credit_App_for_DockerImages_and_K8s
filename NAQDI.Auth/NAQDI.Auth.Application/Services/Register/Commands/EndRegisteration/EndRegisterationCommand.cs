using MediatR;
using CREDIT.Auth.Core.Dto.Authentication.Input;
using CREDIT.Auth.Core.Dto.Authentication.OutPut;

namespace CREDIT.Auth.Application.Services.Register.Commands.EndRegisteration
{
    public record EndRegisterationCommand(EndRegisterInput request) : IRequest<EndRegisterOutput>
    {
    }
}

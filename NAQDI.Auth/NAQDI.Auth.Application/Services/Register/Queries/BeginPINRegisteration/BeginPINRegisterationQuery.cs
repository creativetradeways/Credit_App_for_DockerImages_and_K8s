using CREDIT.Auth.Core.Dto.Authentication.Input;
using MediatR;

namespace CREDIT.Auth.Application.Services.Register.Queries.BeginPINRegisteration
{
    public record BeginPINRegisterationQuery(BeginPINRegisterationInput request) : IRequest<bool>
    {
    }
}

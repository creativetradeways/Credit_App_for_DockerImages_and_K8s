using CREDIT.Auth.Core.Dto.Authentication.Input;
using CREDIT.Auth.Core.Dto.Authentication.OutPut;
using MediatR;

namespace CREDIT.Auth.Application.Services.Login.Queries.VerifyPIN
{

    public record VerifyPINQuery(BeginPINRegisterationInput request) : IRequest<VerifyPINOutput>
    {
    }
}

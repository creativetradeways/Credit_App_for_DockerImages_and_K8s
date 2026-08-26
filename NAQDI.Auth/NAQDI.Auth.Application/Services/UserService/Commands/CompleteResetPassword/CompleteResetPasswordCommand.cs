using MediatR;
using CREDIT.Auth.Core.Dto.Authentication.Input;
using CREDIT.Auth.Core.Dto.Authentication.OutPut;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Auth.Application.Services.UserService.Commands.CompleteResetPassword
{
    public record CompleteResetPasswordCommand(CompleteResetPasswordInput request) : IRequest<CompleteResetPasswordOutput>
    {
    }
}

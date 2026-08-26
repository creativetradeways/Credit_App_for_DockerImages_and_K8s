using MediatR;
using CREDIT.Auth.Core.Dto.Authentication.Input;
using CREDIT.Auth.Core.Dto.Authentication.OutPut;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CREDIT.Auth.Application.Services.Register.Queries.VerifyRegisteration;

namespace CREDIT.Auth.Application.Services.Register.Commands.VerifyRegisteration
{
    public record VerifyRegisterationCommand(EndRegisterInput request) : IRequest<VerifyRegisterOutput>
    {
    }
}

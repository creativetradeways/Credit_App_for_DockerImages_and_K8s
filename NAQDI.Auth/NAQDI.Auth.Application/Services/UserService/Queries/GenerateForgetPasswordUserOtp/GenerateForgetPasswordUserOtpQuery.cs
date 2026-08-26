using MediatR;
using CREDIT.Auth.Core.Dto.Authentication.Input;
using CREDIT.Auth.Core.Dto.Authentication.OutPut;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Auth.Application.Services.UserService.Queries.GenerateForgetPasswordUserOtp
{
    public record GenerateForgetPasswordUserOtpQuery(GenerateForgetPasswordUserOtpInPut request) : IRequest<GenerateForgetPasswordUserOtpOutPut>
    {
    }
}

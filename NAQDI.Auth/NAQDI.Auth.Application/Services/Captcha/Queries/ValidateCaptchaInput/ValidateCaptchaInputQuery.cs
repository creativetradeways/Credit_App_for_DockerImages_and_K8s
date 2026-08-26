using MediatR;
using CREDIT.Auth.Core.Dto.Authentication.Input;
using CREDIT.Auth.Core.Dto.Authentication.OutPut;
using CREDIT.Auth.Core.Dto.Captcha;
using CREDIT.Auth.Core.Dto.IDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Auth.Application.Services.Captcha.Queries.GenerateBase64Captcha
{
    public record ValidateCaptchaQuery(ValidateCaptchaInput request) : IRequest<BaseOutput<bool>>
    {
    }
}

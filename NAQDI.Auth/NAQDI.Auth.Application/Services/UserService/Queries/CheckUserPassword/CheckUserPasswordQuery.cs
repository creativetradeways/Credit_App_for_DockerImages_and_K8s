using MediatR;
using CREDIT.Auth.Core.Dto.Authentication.Input;
using CREDIT.Auth.Core.Dto.Authentication.OutPut;
using CREDIT.Auth.Core.Dto.IDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Credit.Shared.Attributes;

namespace CREDIT.Auth.Application.Services.UserService.Queries.CheckUserPassword
{
    public record CheckUserPasswordQuery : IRequest<BaseOutput<bool>>
    {
        [PasswordValidation]
        public string Password { get; init; }

        public CheckUserPasswordQuery(string password)
        {
            Password = password;
        }
    }
}

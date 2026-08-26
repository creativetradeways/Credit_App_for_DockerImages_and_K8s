using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CREDIT.Auth.Core.Dto.Authentication.Input;
using MediatR;

namespace CREDIT.Auth.Application.Admin.AdminServices.Authenticate.Commands.ChangeAdminUserPassword
{
    public record ChangeAdminUserPasswordCommand(ChangePasswordInput changePasswordInput, string email) : IRequest<bool>;

}

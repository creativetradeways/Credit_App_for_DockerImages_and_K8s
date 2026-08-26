using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CREDIT.Auth.Core.Dto.Authentication.Input;
using CREDIT.Auth.Core.Dto.Authentication.OutPut;
using CREDIT.Auth.Core.Dto.User;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace CREDIT.Auth.Application.Admin.AdminServices.Authenticate.Commands.GetClaimsForRoles
{
    public record GetRoleClaimsCommand(List<string> UserRoles, string UserEmail) : IRequest<List<ClaimDto>>;

}

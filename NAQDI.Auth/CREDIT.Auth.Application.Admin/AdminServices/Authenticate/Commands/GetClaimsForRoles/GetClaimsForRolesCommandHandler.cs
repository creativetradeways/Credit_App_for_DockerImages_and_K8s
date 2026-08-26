using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using CREDIT.Auth.Core.Dto.User;
using CREDIT.Auth.Core.Entities.Identity;
using CREDIT.Auth.Infrastructure.Identity;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;

namespace CREDIT.Auth.Application.Admin.AdminServices.Authenticate.Commands.GetClaimsForRoles
{
    public class GetClaimsForRolesCommandHandler : IRequestHandler<GetRoleClaimsCommand, List<ClaimDto>>
    {
        private readonly RoleManager<ApplicationRole<string>> _roleManager;
        private readonly UserManager<ApplicationUser<string>> _userManager;

        public GetClaimsForRolesCommandHandler(RoleManager<ApplicationRole<string>> roleManager, UserManager<ApplicationUser<string>> userManager)
        {
            _roleManager = roleManager;
            _userManager = userManager;
        }

        //public async Task<List<ClaimDto>> Handle(GetRoleClaimsCommand request, CancellationToken cancellationToken)
        //{
        //    var allClaims = new List<ClaimDto>();

        //    foreach (var roleName in request.UserRoles)
        //    {
        //        var role = await _roleManager.FindByNameAsync(roleName);
        //        if (role == null) continue;

        //        var claims = await _roleManager.GetClaimsAsync(role);

        //        allClaims.AddRange(claims.Select(c => new ClaimDto
        //        {
        //            Type = c.Type,
        //            Value = c.Value
        //        }));
        //    }

        //    // return distinct claims (by Type + Value)
        //    return allClaims
        //        .GroupBy(c => new { c.Type, c.Value })
        //        .Select(g => g.First())
        //        .ToList();
        //}

        public async Task<List<ClaimDto>> Handle(GetRoleClaimsCommand request, CancellationToken cancellationToken)
        {
            var allClaims = new List<ClaimDto>();

            ApplicationUser<string>? user = null;

            if (!string.IsNullOrEmpty(request.UserEmail))
            {
                user = await _userManager.FindByEmailAsync(request.UserEmail);
            }
           
            if (user != null)
            {
                allClaims.Add(new ClaimDto
                {
                    Type = "Name",
                    Value = user.Name ?? user.Email
                });
            }

            // Add Role claims
            foreach (var roleName in request.UserRoles)
            {
                var role = await _roleManager.FindByNameAsync(roleName);
                if (role == null) continue;

                var claims = await _roleManager.GetClaimsAsync(role);

                allClaims.AddRange(claims.Select(c => new ClaimDto
                {
                    Type = c.Type,
                    Value = c.Value
                }));
              
                allClaims.Add(new ClaimDto
                {
                    Type = "Role",
                    Value = roleName,
                });
            }

            return allClaims
                .GroupBy(c => new { c.Type, c.Value })
                .Select(g => g.First())
                .ToList();
        }

    }


}

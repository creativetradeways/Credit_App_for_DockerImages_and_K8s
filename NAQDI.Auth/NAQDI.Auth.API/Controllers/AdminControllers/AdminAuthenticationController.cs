using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Auth.API.Filters;
using CREDIT.Auth.Application.Admin.AdminServices.Authenticate.Commands.BeginAdminLogin;
using CREDIT.Auth.Application.Admin.AdminServices.Authenticate.Commands.BeginAdminRegister;
using CREDIT.Auth.Application.Admin.AdminServices.Authenticate.Commands.ChangeAdminUserPassword;
using CREDIT.Auth.Application.Admin.AdminServices.Authenticate.Commands.EndAdminLogin;
using CREDIT.Auth.Application.Admin.AdminServices.Authenticate.Commands.GetClaimsForRoles;
using CREDIT.Auth.Application.Dashboard.Services.UserServices.Commands.BeginActivate;
using CREDIT.Auth.Application.Dashboard.Services.UserServices.Commands.EndActivateDashoardUser;
using CREDIT.Auth.Core.Dto.Authentication.Input;
using CREDIT.Auth.Core.Dto.Authentication.OutPut;
using CREDIT.Auth.Core.Dto.User;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CREDIT.Auth.API.Controllers.AdminControllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminAuthenticationController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AdminAuthenticationController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize]
        public async Task<ActionResult<BeginAdminRegisterOutput>> BeginAdminRegister([FromBody] BeginAdminRegisterInput input, CancellationToken token)
        {
            return await _mediator.Send(new BeginAdminRegisterCommand(input), token);
        }

        [HttpPost]
        [Route("[action]")]
        [AllowAnonymous]
        public async Task<ActionResult<BeginLoginOutput>> BeginLoginAdminUser([FromBody] BeginAdminLoginInput model, CancellationToken token)
        {
            return Ok(await _mediator.Send(new BeginAdminLoginCommand(model), token));
        }

        [HttpPost]
        [Route("[action]")]
        [AllowAnonymous]
        public async Task<ActionResult<EndLoginOutput>> EndLoginAdminUser([FromBody] EndAdminLoginInput model, CancellationToken token)
        {
            return Ok(await _mediator.Send(new EndAdminLoginCommand(model), token));
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [AllowAnonymous]
        [Route("[action]")]
        public async Task<ActionResult<BeginActivateDashboardAccountOutput>> BeginActivateAdminUser([FromBody] BeginActivateDashboardAccountInput input, CancellationToken token)
        {
            return await _mediator.Send(new BeginAdminActivateCommand(input), token);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [AllowAnonymous]
        [Route("[action]")]
        public async Task<ActionResult<EndActivateDashboardAccountOutput>> EndActivateAdminUser([FromBody] EndActivateDashboardAccountInput input, CancellationToken token)
        {
            return await _mediator.Send(new EndAdminActivateCommand(input), token);
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [AppAuthorize]
        [Route("[action]")]
        public async Task<ActionResult<Dictionary<string, List<ClaimDto>>>> GetClaimsForRoles()
        {
            //if (!User.Identity.IsAuthenticated)
            //    return Unauthorized();

            var roles = User.Claims
                            .Where(c => c.Type == ClaimTypes.Role || c.Type == "RoleNames")
                            .Select(c => c.Value)
                            .ToList();

            var userEmail = User.Claims.FirstOrDefault(c => c.Type == "Email")?.Value;

            var result = await _mediator.Send(new GetRoleClaimsCommand(roles, userEmail));

            return Ok(result);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Authorize]
        [Route("[action]")]
        public async Task<ActionResult<bool>> ChangePassword([FromBody] ChangePasswordInput changePasswordInput, CancellationToken token)
        {
            var email = User.Claims.FirstOrDefault(c => c.Type == "Email")?.Value;
            
            if (string.IsNullOrEmpty(email))
                return Unauthorized("User ID not found");

            return await _mediator.Send(new ChangeAdminUserPasswordCommand(changePasswordInput, email), token);

        }
    }
}

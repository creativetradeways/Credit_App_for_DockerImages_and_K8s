using CREDIT.Auth.Application.Dashboard.Services.UserServices.Commands.BeginLogin;
using CREDIT.Auth.Core.Dto.Authentication.Input;
using CREDIT.Auth.Core.Dto.Authentication.OutPut;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System.Threading;
using Microsoft.AspNetCore.Authorization;
using CREDIT.Auth.Application.Dashboard.Services.UserServices.Commands;
using CREDIT.Auth.Application.Dashboard.Services.UserServices.Commands.BeginActivate;
using CREDIT.Auth.Application.Dashboard.Services.UserServices.Commands.EndActivateDashoardUser;
using CREDIT.Auth.Application.Services.Login.Queries.BeginLogin;
using CREDIT.Auth.Application.Services.Login.Queries.EndLogin;
using CREDIT.Auth.Application.Dashboard.Services.UserServices.Commands.EndLogin;
using CREDIT.Auth.Application.Dashboard.Services.UserServices.Commands.Registeration;
using CREDIT.Auth.API.Filters;
using System;
using CREDIT.Auth.Application.Services.Login.Queries.Logout;
using CREDIT.Auth.Core;
using CREDIT.Auth.Application.Dashboard.Services.UserServices.Commands.ChangePassword;

namespace CREDIT.Auth.API.Controllers.DashboardControllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DashboardAuthenticationController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly AuthAppSettingsConfiguration _settings;

        public DashboardAuthenticationController(IMediator mediator, AuthAppSettingsConfiguration settings)
        {
            _mediator = mediator;
            _settings = settings;
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize]
        public async Task<ActionResult<BeginDashboardRegisterOutput>> BeginDashboardRegister([FromBody] BeginDashboardRegisterInput input, CancellationToken token)
        {
            return await _mediator.Send(new RegisterCommand(input), token);
        }      
        
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [AllowAnonymous]
        [Route("[action]")]
        public async Task<ActionResult<BeginActivateDashboardAccountOutput>> BeginActivateDashboardUser([FromBody] BeginActivateDashboardAccountInput input, CancellationToken token)
        {
            return await _mediator.Send(new BeginActivateCommand(input), token);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [AllowAnonymous]
        [Route("[action]")]
        public async Task<ActionResult<EndActivateDashboardAccountOutput>> EndActivateDashboardUser([FromBody] EndActivateDashboardAccountInput input, CancellationToken token)
        {
            return await _mediator.Send(new EndActivateCommand(input), token);
        }

        [HttpPost]
        [Route("[action]")]
        [AllowAnonymous]
        public async Task<ActionResult<BeginLoginOutput>> BeginLoginDashboardUser([FromBody] BeginDashboardLoginInput model, CancellationToken token)
        {
            return Ok(await _mediator.Send(new BeginLoginCommand(model), token));
        }
        [HttpPost]
        [Route("[action]")]
        [AllowAnonymous]
        public async Task<ActionResult<bool>> BeginChangePasswordDashboardUser([FromBody] ChangePasswordInput model, CancellationToken token)
        {
            return Ok(await _mediator.Send(new BeginChangePasswordCommand(model), token));
        }
        [HttpPost]
        [Route("[action]")]
        [AllowAnonymous]
        public async Task<ActionResult<bool>> EndChangePasswordDashboardUser([FromBody] ChangePasswordInput model, CancellationToken token)
        {
            return Ok(await _mediator.Send(new EndChangePasswordCommand(model), token));
        }
        [HttpPost]
        [Route("[action]")]
        [AllowAnonymous]
        public async Task<ActionResult<bool>> CheckPasswordDashboardUser([FromBody] ChangePasswordInput model, CancellationToken token)
        {
            return Ok(await _mediator.Send(new CheckPasswordCommand(model), token));
        }

        [HttpPost]
        [Route("[action]")]
        [AllowAnonymous]
        public async Task<ActionResult<EndLoginOutput>> EndLoginDashboardUser([FromBody] EndDashboardLoginInput model, CancellationToken token)
        {
            return Ok(await _mediator.Send(new EndLoginCommand(model), token));

        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize]
        public async Task<ActionResult<IdentityOutputBase<bool>>> Logout(CancellationToken token)
        {
            if (_settings.Settings.IsRunningOnLocalhost)
            {
                Response.Cookies.Append("jwt", "",
                new CookieOptions
                {
                    HttpOnly = true,
                    Secure = false,
                    SameSite = SameSiteMode.None,
                    Expires = DateTimeOffset.UtcNow.AddDays(-1) // expired
                });
            }
            else
            {
                Response.Cookies.Append("jwt", "", new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.None,                    
                    Expires = DateTimeOffset.UtcNow.AddDays(-1), // expired
                    Domain = ".credit.sa"
                });
            }

            return Ok(await _mediator.Send(new LogoutQuery(), token));
        }


    }
}

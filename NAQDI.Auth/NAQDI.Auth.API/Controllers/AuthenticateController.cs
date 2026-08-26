using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using CREDIT.Auth.API.Filters;
using CREDIT.Auth.Core.Dto.Authentication;
using CREDIT.Auth.Core.Dto.Authentication.Input;
using CREDIT.Auth.Core.Dto.Authentication.OutPut;
using CREDIT.Auth.Core.Global;
using CREDIT.Auth.Core.Helpers;
using System.Threading;
using CREDIT.Integration.Application.Services.Interfaces;
using CREDIT.Integration.Core.Dto.BlackList;
using CREDIT.Integration.Core.Dto.IDto;
using MediatR;
using CREDIT.Auth.Application.Services.Login.Queries.BeginLogin;
using CREDIT.Auth.Application.Services.Login.Queries.EndLogin;
using CREDIT.Auth.Application.Services.Login.Queries.Logout;
using CREDIT.Auth.Application.Services.UserService.Commands.ActivateEmail;
using CREDIT.Auth.Application.Services.UserService.Commands.ChangeEmail;
using CREDIT.Auth.Application.Services.UserService.Queries.ResendActivationEmail;
using CREDIT.Auth.Application.Services.UserService.Queries.ForgetPassword;
using CREDIT.Auth.Application.Services.UserService.Commands.CompleteForgetPassword;
using CREDIT.Auth.Application.Services.UserService.Queries.GenerateForgetPasswordUserOtp;
using CREDIT.Auth.Application.Services.UserService.Queries.GetUserInfo;
using CREDIT.Auth.Application.Services.UserService.Queries.CheckUserPassword;
using CREDIT.Auth.Application.Services.UserService.Queries.IsExpiredForgetPasswordLink;
using CREDIT.Auth.Application.Services.UserService.Commands.CompleteDeleteAccount;
using CREDIT.Auth.Application.Services.UserService.Queries.StartDeleteAccount;
using CREDIT.Auth.Application.Services.UserService.Commands.EndUpdateUserInfo;
using CREDIT.Auth.Application.Services.UserService.Queries.BeginUpdateUserInfo;
using CREDIT.Auth.Application.Services.UserService.Queries.ResendOtp;
using CREDIT.Auth.Application.Services.UserService.Queries.VerifyOtp;
using CREDIT.Auth.Application.Services.UserService.Queries.GetUserSession;
using CREDIT.Auth.Application.Services.UserService.Commands.CompleteResetPassword;
using CREDIT.Auth.Application.Services.UserService.Commands.ResetPassword;
using CREDIT.Integration.Application.Services.BlackList.Queries.GetClientStatus;
using CREDIT.Auth.Application.Services.Register.Queries.BeginRegisteration;
using CREDIT.Auth.Application.Services.Register.Commands.EndRegisteration;
using CREDIT.Auth.Application.Services.Register.Commands.VerifyRegisteration;
using CREDIT.Auth.Application.Services.Register.Queries.VerifyRegisteration;
using System;
using CREDIT.Auth.Application.Services.UserService.Queries.GetEmailActivated;
using CREDIT.Auth.Application.Services.Register.Queries.BeginPINRegisteration;
using CREDIT.Auth.Application.Services.Login.Queries.VerifyPIN;

namespace CREDIT.Auth.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthenticateController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AuthenticateController(
            IMediator mediator
            )
        {
            _mediator = mediator;
        }




        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        public async Task<ActionResult<BeginRegisterOutput>> BeginRegister([FromBody] BeginRegisterInput input, CancellationToken token)
        {
            if (input.isHijriDate)

            {
                input.ClientDateOfBirth = Utilities.ConvertHijriToGregorian(input.ClientDateOfBirth);
            }
            return await _mediator.Send(new BeginRegisterQuery(input), token);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        public async Task<ActionResult<bool>> BeginPINRegister([FromBody] BeginPINRegisterationInput input, CancellationToken token)
        {
            return await _mediator.Send(new BeginPINRegisterationQuery(input), token);
        }
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        public async Task<ActionResult<VerifyPINOutput>> VerifyPIN([FromBody] BeginPINRegisterationInput input, CancellationToken token)
        {
            return await _mediator.Send(new VerifyPINQuery(input), token);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        public async Task<ActionResult<VerifyRegisterOutput>> VerifyRegister([FromBody] EndRegisterInput input, CancellationToken token)
        {
            return await _mediator.Send(new VerifyRegisterationCommand(input), token);

        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        public async Task<ActionResult<EndRegisterOutput>> EndRegister([FromBody] EndRegisterInput input, CancellationToken token)
        {
            return await _mediator.Send(new EndRegisterationCommand(input), token);

        }


        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        public async Task<ActionResult<ActivateEmailOutput>> ActivateEmail(ActivateEmailInput input, CancellationToken token)
        {

            return Ok(await _mediator.Send(new ActivateEmailCommand(input), token));
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        public async Task<ActionResult<ActivateEmailOutput>> ChangeEmail(ActivateEmailInput input, CancellationToken token)
        {
            ActivateEmailOutput output = await _mediator.Send(new ChangeEmailCommand(input), token);
            return Ok(output);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        public async Task<ActionResult<ResendActivateEmailOutput>> ReSendActivationEmail(ResendActivateEmailInput input, CancellationToken token)
        {
            ResendActivateEmailOutput output = await _mediator.Send(new ResendActivationEmailQuery(input), token);
            return Ok(output);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        public async Task<ActionResult<ForgetPasswordOutput>> ForgotPassword(ForgetPasswordInput input, CancellationToken token)
        {
            ForgetPasswordOutput output = await _mediator.Send(new ForgetPasswordQuery(input), token);
            return Ok(output);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        public async Task<ActionResult<CompleteForgetPasswordOutput>> CompleteForgotPassword(CompleteForgetPasswordInput input, CancellationToken token)
        {
            CompleteForgetPasswordOutput output = await _mediator.Send(new CompleteForgetPasswordCommand(input), token);//await userService.CompleteForgetPassword(input,token);
            return Ok(output);
        }



        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        public async Task<ActionResult<GenerateForgetPasswordUserOtpOutPut>> GenerateForgetPasswordUserOtp(GenerateForgetPasswordUserOtpInPut input, CancellationToken token)
        {
            GenerateForgetPasswordUserOtpOutPut output = await _mediator.Send(new GenerateForgetPasswordUserOtpQuery(input), token);
            return Ok(output);
        }


        [HttpPost]
        [Route("[action]")]
        public async Task<ActionResult<BeginLoginOutput>> BeginLogin([FromBody] BeginLoginInput model, CancellationToken token)
        {
            return Ok(await _mediator.Send(new BeginLoginQuery(model), token));
        }

        [HttpPost]
        [Route("[action]")]
        public async Task<ActionResult<EndLoginOutput>> EndLogin([FromBody] EndLoginInput model, CancellationToken token)
        {
            return Ok(await _mediator.Send(new EndLoginQuery(model), token));

        }


        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize]
        public async Task<ActionResult<ResetPasswordOutput>> ResetPassword([FromBody] ResetPasswordInput input, CancellationToken token)
        {
            return Ok(await _mediator.Send(new ResetPasswordCommand(input), token));
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize]
        public async Task<ActionResult<CompleteResetPasswordOutput>> CompleteResetPassword([FromBody] CompleteResetPasswordInput input, CancellationToken token)
        {
            return Ok(await _mediator.Send(new CompleteResetPasswordCommand(input), token));
        }


        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize]

        public async Task<SessionDto> GetUserSession(CancellationToken token)
        {
            return await _mediator.Send(new GetUserSessionQuery(), token);
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize]
        public async Task<ActionResult<IdentityOutputBase<bool>>> Logout(CancellationToken token)
        {
            return Ok(await _mediator.Send(new LogoutQuery(), token));
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        public async Task<ActionResult<ResendOTPOutput>> ResendOTP([FromBody] ResendOtpInPut input, CancellationToken token)
        {
            return Ok(await _mediator.Send(new ResendOtpQuery(input), token));
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        public async Task<ActionResult<VerifyOTPOutput>> VerifyOTP([FromBody] VerifyOtpInPut input, CancellationToken token)
        {
            return Ok(await _mediator.Send(new VerifyOtpQuery(input), token));
        }

        [HttpPost]
        [AppAuthorize]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        public async Task<ActionResult<BeginUpdateUserInfoOutput>> BeginUpdateUserInfo(BeginUpdateUserInfoInput input, CancellationToken token)
        {
            var output = await _mediator.Send(new BeginUpdateUserInfoQuery(input), token);
            return Ok(output);
        }


        [HttpPost]
        [AppAuthorize]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        public async Task<ActionResult<EndUpdateUserInfoOutput>> EndUpdateUserInfo(EndUpdateUserInfoInput input, CancellationToken token)
        {
            EndUpdateUserInfoOutput output = await _mediator.Send(new EndUpdateUserInfoCommand(input), token);
            return Ok(output);
        }



        [HttpPost]
        [AppAuthorize]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        public async Task<ActionResult<DeteleAccountOutput>> StartDeleteAccount(DeleteAccountInput input, CancellationToken token)
        {
            DeteleAccountOutput output = await _mediator.Send(new StartDeleteAccountQuery(input), token);
            return Ok(output);
        }

        [HttpPost]
        [AppAuthorize]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        public async Task<ActionResult<CompleteDeleteAccountOutput>> CompleteDeleteAccount(CompleteDeleteAccountInput input, CancellationToken token)
        {
            CompleteDeleteAccountOutput output = await _mediator.Send(new CompleteDeleteAccountCommand(input), token);
            return Ok(output);
        }

        [HttpPost]
        [AllowAnonymous]
        [Route("[action]")]
        public async Task<ActionResult> ExpiredForgetPasswordLink(ExpiredForgetPasswordLinkInPut input, CancellationToken token)
        {
            var output = await _mediator.Send(new IsExpiredForgetPasswordLinkQuery(input.Key), token);
            return Ok(output);
        }

        [HttpPost]
        [AppAuthorize]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        public async Task<ActionResult> CheckUserPassword(string password, CancellationToken token)
        {
            var output = await _mediator.Send(new CheckUserPasswordQuery(password), token);
            return Ok(output);

        }


        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AllowAnonymous]
        public async Task<ActionResult<BaseOutput<GetClientStatusOutput>>> GetClientStatus([FromBody] GetClientStatusInput input, CancellationToken token)
        {
            var output = await _mediator.Send(new BlackListQuery(input.ClientId, GlobalInfo.Channel, GlobalInfo.lang), token);
            return output;
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize]
        public async Task<ActionResult<bool>> GetClientEmailActivated(CancellationToken token)
        {
            var output = await _mediator.Send(new GetEmailActivatedQuery());
            return output;
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize]
        public async Task<ActionResult<GetUserInfoOutput>> GetUserInfo(CancellationToken token)
        {
            var output = await _mediator.Send(new GetUserInfoQuery(), token);
            return Ok(output);
        }

    }
}

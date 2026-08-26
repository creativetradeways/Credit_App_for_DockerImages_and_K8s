using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc; 
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using CREDIT.Auth.API.Filters;
using CREDIT.Auth.Core.Dto.Complains.Output;
using CREDIT.Auth.Core.Dto.Complains.Input;
using CREDIT.Auth.Application.Services.UseCases;
using System.Threading;
using MediatR;
using CREDIT.Auth.Application.Services.Captcha.Queries.GenerateBase64Captcha;
using System;
using CREDIT.Auth.Application.Services.UserService.Queries.VerifyOtp;

namespace CREDIT.Auth.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [AppAuthorize]
    public class ComplainsController : Controller
    {
        private readonly IMediator _mediator;
        public ComplainsController(IMediator mediator)
        {
            _mediator = mediator;

        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AllowAnonymous]
        public async Task<ActionResult<CreateComplainOutputDto>> CreateComplain(CreateComplainInputDto input, CancellationToken token)
        {
            CreateComplainOutputDto output = await _mediator.Send(new ComplainCommand(input), token);
            return Ok(output);
        }
    }
}

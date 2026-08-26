using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using CREDIT.Auth.Infrastructure.Helpers;
using Newtonsoft.Json;
using System.Threading.Tasks;
using System;
using CREDIT.Auth.API.Filters;
using CREDIT.Auth.Core.Dto.Captcha;
using CREDIT.Auth.Core.Dto.IDto;
using CREDIT.Auth.Application.Services.UseCases;
using System.Threading;
using MediatR;
using CREDIT.Auth.Application.Services.Captcha.Queries.GenerateBase64Captcha;
using CREDIT.Auth.Core;
using Credit.Shared.Helpers;

namespace CREDIT.Auth.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //[AppAuthorize]
    public class CaptchaController : ControllerBase
    {
        //private const string SHARED_SECRET = "xYD_3h95?D&*&rTL"; 
        private readonly IMediator _mediator;
        private readonly AuthAppSettingsConfiguration _settings;

        public CaptchaController(
            IMediator mediator, 
            AuthAppSettingsConfiguration settings)
        {
            _mediator = mediator;
            _settings = settings;
        }

        [HttpGet]
        [AllowAnonymous]
        [Route("[action]")]
        public async Task<ActionResult<CaptchaInput>> Get(  CancellationToken token)
        {
            int num = new Random().Next(1000, 9999);
            string str = await _mediator.Send(new GenerateBase64CaptchaQuery(num.ToString()), token); 
            string img = $"data:image/jpeg;base64,{str}";
            var captchaToken =
                new CaptchaToken()
                {
                    Captcha = num.ToString(),
                    ExpiryDate = DateTime.Now.AddSeconds(605)
                };
            string res = AESEncryption.Encrypt(JsonConvert.SerializeObject(captchaToken), _settings.Settings.SecurityManager);

            return Ok(new CaptchaInput { Image = img, Token = res, ExpiredInSeconds = 600 });
        }


        [HttpPost]
        [AllowAnonymous]
        [Route("[action]")]
        public async Task<ActionResult> ValidateCaptcha([FromBody] ValidateCaptchaInput model, CancellationToken token)
        {
            var output = await _mediator.Send(new ValidateCaptchaQuery(model), token);  
            return Ok(output);
        }



    }
}

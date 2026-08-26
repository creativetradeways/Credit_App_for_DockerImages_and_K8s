using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using System.Linq;
using System.Threading;
using CREDIT.Integration.API.Filters;
using CREDIT.Integration.Application.Services.Interfaces;
using CREDIT.Integration.Application.Services.Email;

namespace CREDIT.Integration.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmailNotificationController : ControllerBase
    {
        private readonly IEmailNotificationService _mailSender;


        public EmailNotificationController(IEmailNotificationService mailSender)
        {
            _mailSender = mailSender;
        }
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        public async Task<ActionResult> Send([FromBody] SendEmailInput model, CancellationToken token)
        {
            try
            {
                bool sent = await _mailSender.SendEmail(model, token);
                return Ok(sent);
            }
            catch (System.Exception ex)
            {
                Serilog.Log.Information("OS: Email Sending Exception is " + ex.InnerException);
                return BadRequest();
            }
          
        }

    }
}

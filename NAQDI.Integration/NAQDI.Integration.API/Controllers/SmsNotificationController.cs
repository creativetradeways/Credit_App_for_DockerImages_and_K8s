using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using System.Linq;
using System.Collections.Generic;

using System.Threading;
using System.Runtime.InteropServices;
using CREDIT.Integration.Application.Services.SMS;
using CREDIT.Integration.Application.Services.Interfaces;

namespace CREDIT.Integration.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class SmsNotificationController : ControllerBase
    {
        public readonly ISMSProvider _smsProvider;
        public SmsNotificationController(ISMSProvider smsProvider)
        {
            _smsProvider =  smsProvider;
        }

       
        [ProducesResponseType(StatusCodes.Status200OK)]      
        [HttpPost("Send")]
        public async Task<ActionResult> Send([FromBody] SMSRequestDTO model, CancellationToken token)
        {            
            SMSResponseDTO result = await _smsProvider.SendSms(model, token);
            return Ok(result);
        }

    }
} 
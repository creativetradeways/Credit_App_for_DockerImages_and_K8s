using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using CREDIT.Auth.API.Filters;
using CREDIT.Auth.Application.Services.Devices.Commands;
using CREDIT.Auth.Application.Services.Devices.Queries;
using CREDIT.Auth.Application.Services.UseCases;
using CREDIT.Auth.Application.Services.UseCases.DTO;
using CREDIT.Auth.Application.Services.UserService.Queries.VerifyOtp;
using CREDIT.Auth.Core.Dto.Tickets;
using CREDIT.Auth.Core.Entities.Tickets;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.PersonalLoan.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [AppAuthorize]
    public class DeviceController : ControllerBase
    {
        private readonly IMediator _mediator;

        public DeviceController(IMediator mediator)
        {
            this._mediator = mediator;
        }

        [HttpGet]
        [AppAuthorize]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        public async Task<ActionResult<List<DeviceDTO>>> GetUserDevices(CancellationToken token)
        {
            var output = await _mediator.Send(new GetUserDevicesQuery(), token);
            return Ok(output);
        }


        [HttpGet("BeginDeleteUserDevice")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [AppAuthorize]
        public async Task<ActionResult<OtpDTO>> BeginDeleteUserDevice([FromQuery] string deviceId, CancellationToken token)
        {
            return Ok(await _mediator.Send(new BeginDeleteDeviceCommand(deviceId, 1), token));
        }

        [HttpGet("DeleteUserDeviceById")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [AppAuthorize]
        public async Task<ActionResult<bool>> DeleteUserDeviceById([FromQuery] string deviceId, CancellationToken token)
        {
            bool output = await _mediator.Send(new DeleteDeviceCommand(deviceId, 1), token);
            return Ok(output);
        }
    }
}

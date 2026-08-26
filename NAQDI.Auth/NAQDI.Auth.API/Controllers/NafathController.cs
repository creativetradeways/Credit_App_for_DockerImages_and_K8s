using AutoMapper;
using CREDIT.Auth.API.Filters;
using CREDIT.Auth.Application.Services.UseCases;
using CREDIT.Auth.Core.Dto.Complains.Input;
using CREDIT.Auth.Core.Dto.Complains.Output;
using CREDIT.Auth.Core.Global;
using CREDIT.Integration.Application.Services.Interfaces;
using CREDIT.Integration.Application.Services.Nafath;
using CREDIT.Integration.Application.Services.Nafath.Queries.CallBack;
using CREDIT.Integration.Application.Services.Nafath.Queries.RetriveRequestStatus;
using CREDIT.Integration.Application.Services.Nafath.Queries.SendRequest;
using CREDIT.Integration.Core.Dto.Integeration.Nafath;
using CREDIT.Integration.Core.Dto.Nafath.Input;
using CREDIT.Integration.Core.Dto.Nafath.Output;
using CREDIT.Integration.Core.Enum;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using YamlDotNet.Core.Tokens;

namespace CREDIT.Auth.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //[AppAuthorize]
    public class NafathController : Controller
    {
        private readonly IMediator _mediator;
        private readonly GlobalInfo _globalInfo;

        public NafathController(INafathService service, GlobalInfo globalInfo, IMediator mediator)
        {
            _mediator = mediator;
            _globalInfo = globalInfo;
        }

 
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        //[AppAuthorize]  
        public async Task<ActionResult<SendNafathResponseModel>> RequestNafathStatus(GetNafathStatusInput input, CancellationToken token)
        {
            //var output = await _mediator.Send(new SendNafathRequestQuery(new SendNafathRequestModel {service = "OpenAccount" ,nationalId = input.ClientId }),token);
            var output = await _mediator.Send(new SendNafathRequestQuery(new SendNafathRequestModel { service = ((NafathServiceEnum)input.Nafathservice).ToString(), nationalId = input.ClientId}),token);
            return Ok(output);
        }
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        //[AppAuthorize]  
        public async Task<ActionResult> NafathCallBack(NafathCallBackInput input, CancellationToken token)
        {
             await _mediator.Send(new NafathCallBackQuery(input),token);
            return Ok();
        }
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        //[AppAuthorize] 

        public async Task<ActionResult<NafathRequestOutput>> GetNafathRequestStatus(NafathRequestInput input, CancellationToken token)
        {
            var output = await _mediator.Send(new RetriveNafathRequestStatusQuery(input), token);
            return Ok(output);
        }


    }
}

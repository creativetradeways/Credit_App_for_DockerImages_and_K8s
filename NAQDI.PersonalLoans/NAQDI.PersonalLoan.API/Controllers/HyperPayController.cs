using CREDIT.Auth.Core.Dto.Complains.Input;
using CREDIT.Integration.Core.Dto.Integeration.HyperPay.InPut;
using CREDIT.Integration.Core.Dto.Integeration.HyperPay.OutPut;
using CREDIT.PersonalLoan.API.Filters;
using CREDIT.PersonalLoan.Application.Services.HyperPay.Queries.CreateCheckOut;
using CREDIT.PersonalLoan.Application.Services.HyperPay.Queries.HyperPayAmount;
using CREDIT.PersonalLoan.Application.Services.HyperPay.Queries.PaymentStatus;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.PersonalLoan.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //[AppAuthorize]
    public class HyperPayController : Controller
    {
        private readonly IMediator _mediator;

        public HyperPayController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize]
        public async Task<ActionResult<HyperPayCheckoutOutputDTO>> CreateCheckOut(HyperPayCheckoutInPutDTO incomingRequest, CancellationToken token)
        {
            incomingRequest.ProductTypeId=1; // Personal Loan
            HyperPayCheckoutOutputDTO output = await _mediator.Send(new CreateCheckOutQuery(incomingRequest), token);
            return Ok(output);
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize]
        public async Task<ActionResult<HyperPayAmountOutDTO>> GetFeeAmount([FromQuery] HyperPayAmountInPutDTO input, CancellationToken token)
        {
            HyperPayAmountOutDTO output = await _mediator.Send(new HyperPayAmountQuery(input), token);
            return Ok(output);
        }


        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
      //  [AppAuthorize]
        public async Task<ActionResult<HyperPayPaymentStatusOutputDTO>> HyperpayPaymentStatus(HyperPayPaymentStatusInputDTO incomingRequest, CancellationToken token)
        {
            HyperPayPaymentStatusOutputDTO output = await _mediator.Send(new PaymentStatusQuery(incomingRequest), token);
            return Ok(output);
        }



    }
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using CREDIT.CreditCard.API.Filters;
using System.Threading.Tasks;
using System.Collections.Generic;
using CREDIT.CreditCard.Application.Services.UseCases;
using System.Threading;
using CREDIT.CreditCard.Application;
using MediatR;
using CREDIT.CreditCard.Application.Services.Funding.Commands.GetFunding;
using CREDIT.CreditCard.Application.Services.Funding.Queries.GeFundingFile;
using CREDIT.CreditCard.Application.Services.Funding.Commands.CheckoutFunding;
using CREDIT.CreditCard.Application.Services.Funding.Commands;
using CREDIT.CreditCard.Application.Services.Funding.Queries;
using CREDIT.Application.DTO.Dto.Funding.Input;
using CREDIT.Application.DTO.Dto.Funding.Output;
using CREDIT.Core.Dto.Funding.Output;
using CREDIT.Core.Dto.Integraion.Funding;
using CREDIT.Core.Enum;
using Newtonsoft.Json;
using System.Collections.Immutable;
using CREDIT.CreditCard.Application.Services.Funding.Commands.GetAllInitialFundings;
using CREDIT.CreditCard.Application.Services.Funding.Commands.GetAllFinalFundings;
using CREDIT.CreditCard.Application.Services.Funding.Commands.RejectFunding;

namespace CREDIT.CreditCard.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class FundingRequestController : Controller
    {
        
        private readonly IMediator _mediator;

        public FundingRequestController(   
            IMediator mediator)
        {              
            _mediator = mediator;
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize]
        public async Task<ActionResult<GetInitialFundingOutputDto>> GetInitialFunding(GetInitialFundingInputDto input, CancellationToken token)
        {
            GetInitialFundingOutputDto output = await _mediator.Send(new GetInitialFundingCommand(input), token); 
            //GetInitialFundingOutputDto output = await _fundingService.GetInitialFunding(input, Constants.ProductTypeId, token);
            return Ok(output);
        }

		[HttpGet("GetAllInitialFundings")]
		[ProducesResponseType(StatusCodes.Status200OK)]
		//[Route("[action]")]
		[AppAuthorize]
		public async Task GetAllInitialFundings(string clientId, string externalId, CancellationToken token)
		{
			HttpContext.Response.ContentType = "text/event-stream";
			//HttpContext.Response.Headers.CacheControl = "no-cache";
			//HttpContext.Response.Headers.Connection = "keep-alive";

			GetInitialFundingInputDto inputDto = new GetInitialFundingInputDto
			{
				ClientId = clientId,
				ExternalId = externalId
			};

			List<GetAllInitialFundingOutputDto> output = await _mediator.Send(new GetAllInitialFundingsCommand(inputDto), token);

			foreach (var item in output)
			{
				if (token.IsCancellationRequested)
					break;

				await Response.WriteAsync($"data: ");
				await System.Text.Json.JsonSerializer.SerializeAsync(Response.Body, item);
				await Response.WriteAsync($"\n\n");
				await Response.Body.FlushAsync();
				//await Task.Delay(2000);                
			}

			await HttpContext.Response.CompleteAsync();
		}

		[HttpGet("GetAllFinalFundings")]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[AppAuthorize]
		public async Task GetAllFinalFundings(string clientId, string externalId, CancellationToken token)
		{
			HttpContext.Response.ContentType = "text/event-stream";
			//HttpContext.Response.Headers.CacheControl = "no-cache";
			//HttpContext.Response.Headers.Connection = "keep-alive";

			GetFundingInputDto inputDto = new GetFundingInputDto
			{
				ClientId = clientId,
				ExternalId = externalId
			};

			List<GetAllFinalFundingOutputDto> output = await _mediator.Send(new GetAllFinalFundingCommand(inputDto), token);

			foreach (var item in output)
			{
				if (token.IsCancellationRequested)
					break;

				await Response.WriteAsync($"data: ");
				await System.Text.Json.JsonSerializer.SerializeAsync(Response.Body, item);
				await Response.WriteAsync($"\n\n");
				await Response.Body.FlushAsync();
				//await Task.Delay(2000);                
			}

			await HttpContext.Response.CompleteAsync();
		}

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize]
        public async Task<ActionResult<RejectFundingOutput>> RejectFunding(RejectFundingInput input, CancellationToken token)
        {
            RejectFundingOutput output = await _mediator.Send(new RejectFundingCommand(input), token);

            return Ok(output);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize]
        public async Task<ActionResult<GetFundingOutputDto>> GetFunding(GetFundingInputDto input, CancellationToken token)
        {
            var output = await _mediator.Send(new GetFundingCommand(input), token);
            //GetFundingOutputDto output = await _fundingService.GetFunding(input, Constants.ProductTypeId, token);
            return Ok(output);
        }


        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize]
        public async Task<ActionResult<UpdateInitialFundingOutputDto>> UpdateInitialFunding(UpdateInitialFundingInputDto input, CancellationToken token)
        {
            UpdateInitialFundingOutputDto output = await _mediator.Send(new UpdateInitialFundingRequestCommand(input, Constants.ProductTypeId), token);
            return Ok(output);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        public async Task<IActionResult> DownloadFundingDocument(DownloadFundingDocumentInputDto input, CancellationToken token)
        {
            byte[] output = await _mediator.Send(new GeFundingFileCommand(input), token);
            //byte[] output = await _fundingService.GeFundingFile(input, Constants.ProductTypeId, token);
            if (output == null)
                return NotFound();
            else
                return File(output, "application/pdf");
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize]
        public async Task<ActionResult<SubmitFundingOutput>> SubmitFunding(SubmitFundingInputDto input, CancellationToken token)
        {
            SubmitFundingOutput output = await _mediator.Send(new SubmitFundingCommand(input), token);
            //SubmitFundingOutput output = await _fundingService.SubmitFunding(input, Constants.ProductTypeId, token);
            return Ok(output);
        }


        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize]
        public async Task<ActionResult<SendOTPOutputDto>> SendOTP([FromBody] SendOtpInputDto input, CancellationToken token)
        {
            return Ok(await _mediator.Send(new SendOtpCommand(input, Constants.ProductTypeId), token));
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize]
        public async Task<ActionResult<VerifyOTPOutputDto>> VerifyOtp(VerifyOTPInputDto input, CancellationToken token)
        {
            VerifyOTPOutputDto output = await _mediator.Send(new  VerifyOtpCommand(input , Constants.ProductTypeId), token);
            return Ok(output);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize]
        public async Task<ActionResult<CheckoutFundingOutputDto>> CheckoutFunding(CheckoutFundingInputDto input, CancellationToken token)
        {
            CheckoutFundingOutputDto output = await _mediator.Send(new CheckoutFundingCommand(input), token);
            //CheckoutFundingOutputDto output = await _fundingService.CheckoutFunding(input, Constants.ProductTypeId, token);
            return Ok(output);
        }


        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize]
        public async Task<ActionResult<UploadAccountStatementOutputDto>> UploadAccountStatement(IFormFile file, string referenceId, CancellationToken token)
        {
            UploadAccountStatementOutputDto output =await _mediator.Send(new  UploadAccountStatementCommand(file, referenceId  ), token);
            return Ok(output);
        }


        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AllowAnonymous]
        public async Task<ActionResult<CanGetFundingOutputDto>> CanGetFunding(CanGetFundingInputDto input, CancellationToken token)
        {
            CanGetFundingOutputDto output = await _mediator.Send(new CanGetFundingCommand(input), token);
            return Ok(output);
        }


        #region FakeUrls
        [HttpPost]
        [AllowAnonymous]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        public ActionResult<string> AlarabiQuotation()
        {
            return Ok(
"{\"referenceId\":\"bd06ererd4223sd\",\"statusCode\":\"2\",\"errors\":[]}"
    );

            //return Ok(
            // "{\"ReferenceId\":\"126738e266f2c98\",\"StatusCode\":\"1\",\"Errors\":[],\"QuotationNo\":\"114455222\",\"QuotationExpiryDate\":\"2024-04-13\",\"FirstPayment\":\"2024-10-22\",\"AdminFees\":\"100\",\"LoanStartDate\":\"2024-07-13\",\"LoanEndDate\":\"2026-08-13\",\"InterestRateType\":\"true\",\"CreditCardFeatures\":\"1000نقطهترحيبية\",\"CreditCardType\":\"1\",\"CreditCardName\":\"CreditCard\",\"CreditCardDescription\":\"PlatiniumCreditCard\",\"ThereIsAccount\":\"true\",\"SalaryAccount\":\"true\",\"RequierdOpenAccount\":\"true\",\"CreditCardFees\":[{\"PercentageValue\":\"3\",\"FeesCode\":\"1\",\"FeesValue\":\"10\"},{\"PercentageValue\":\"3\",\"FeesCode\":\"2\",\"FeesValue\":\"20\"},{\"PercentageValue\":\"3\",\"FeesCode\":\"3\",\"FeesValue\":\"30\"},{\"PercentageValue\":\"3\",\"FeesCode\":\"4\",\"FeesValue\":\"40\"},{\"PercentageValue\":\"3\",\"FeesCode\":\"5\",\"FeesValue\":\"50\"},{\"PercentageValue\":\"3\",\"FeesCode\":\"1\",\"FeesValue\":\"10\"},{\"PercentageValue\":\"3\",\"FeesCode\":\"6\",\"FeesValue\":\"60\"},{\"PercentageValue\":\"3\",\"FeesCode\":\"7\",\"FeesValue\":\"70\"},{\"PercentageValue\":\"3\",\"FeesCode\":\"8\",\"FeesValue\":\"80\"},{\"PercentageValue\":\"3\",\"FeesCode\":\"9\",\"FeesValue\":\"90\"}],\"Attachmentfromfinanceprovider\":[ ],\"AttachmentToUploadByClient\":[]}");

        }


        [HttpPost]
        [AllowAnonymous]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        public ActionResult<string> AlrajhiQuotation()
        {
            return Ok(
              "{\"ReferenceId\":\"126738e266f2c98\",\"StatusCode\":\"1\",\"Errors\":[],\"QuotationNo\":\"114455222\",\"QuotationExpiryDate\":\"2024-04-13\",\"FirstPayment\":\"2024-10-22\",\"AdminFees\":\"100\",\"LoanStartDate\":\"2024-07-13\",\"LoanEndDate\":\"2026-08-13\",\"InterestRateType\":\"true\",\"CreditCardFeatures\":\"1000نقطهترحيبية\",\"CreditCardType\":\"1\",\"CreditCardName\":\"CreditCard\",\"CreditCardDescription\":\"PlatiniumCreditCard\",\"ThereIsAccount\":\"true\",\"SalaryAccount\":\"true\",\"RequierdOpenAccount\":\"true\",\"CreditCardFees\":[{\"PercentageValue\":\"3\",\"FeesCode\":\"1\",\"FeesValue\":\"10\"},{\"PercentageValue\":\"3\",\"FeesCode\":\"2\",\"FeesValue\":\"20\"},{\"PercentageValue\":\"3\",\"FeesCode\":\"3\",\"FeesValue\":\"30\"},{\"PercentageValue\":\"3\",\"FeesCode\":\"4\",\"FeesValue\":\"40\"},{\"PercentageValue\":\"3\",\"FeesCode\":\"5\",\"FeesValue\":\"50\"},{\"PercentageValue\":\"3\",\"FeesCode\":\"1\",\"FeesValue\":\"10\"},{\"PercentageValue\":\"3\",\"FeesCode\":\"6\",\"FeesValue\":\"60\"},{\"PercentageValue\":\"3\",\"FeesCode\":\"7\",\"FeesValue\":\"70\"},{\"PercentageValue\":\"3\",\"FeesCode\":\"8\",\"FeesValue\":\"80\"},{\"PercentageValue\":\"3\",\"FeesCode\":\"9\",\"FeesValue\":\"90\"}],\"Attachmentfromfinanceprovider\":[ ],\"AttachmentToUploadByClient\":[]}");

        }

        [HttpPost]
        [AllowAnonymous]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        public ActionResult<string> AlahliQuotation()
        {
            var data = new FundingResponseDto
            {
                ReferenceId = "126738e266f2c98",
                StatusCode = StatusCodeEnum.Success,
                Errors = new List<ErrorDto>(),
                QuotationNo = "1144558899",
                QuotationExpiryDate = new System.DateTime(2024, 4, 13),
                MaxLimitOfFinancing = 2000000,
                AdminFees = 2000,
                LoanStartDate = new System.DateTime(2024, 7, 10),
                LoanEndDate = new System.DateTime(2026, 7, 10),
                AnnualInterest = 4,
                AmountFinancing = 80000,
                TotalAmountFinancing = 80000,
                MonthlyPayment = 1200,
                ProfitRate = 70,
                FinancePeriod = 9,
                InterestRateType = true,
                CreditCardType = 1,
                CreditCardDescription = "Description",
                CreditCardFeatures = "Features",
                CreditCardName = "Credit Card Name",
                CreditCardFees = new List<FundingFeesDto>
                    {
                        new FundingFeesDto
                        {
                            PercentageValue = 3,
                            FeesCode = 1,
                            FeesValue = 10
                        }
                    },
                Attachmentfromfinanceprovider = new List<AttachmentDto>
             {
                new AttachmentDto
                {
                    AttachmentCode = 1,
                    AttachmentFileName = "https://www.africau.edu/images/default/sample.pdf",
                    AttachmentNameAr = "test.pdf",
                    AttachmentNameEn = "test.pdf",
                    AttachmentFile = null
                }
            },
                AttachmentToUploadByClient = new List<AttachmentToUploadByClientOutPut>
             {
                new AttachmentToUploadByClientOutPut
                {
                    AttachmentCode = AttachmentEnum.LoanProposal,
                    AttachmentNameAr = "test11",
                    AttachmentNameEn = "test11"
                },
                new AttachmentToUploadByClientOutPut
                {
                    AttachmentCode = AttachmentEnum.LoanProposal,
                    AttachmentNameAr = "test22",
                    AttachmentNameEn = "test22"
                }
            },
                ThereIsAccount = false,
                SalaryAccount = false,
                RequierdOpenAccount = true
            };
            string jsonString = JsonConvert.SerializeObject(data, Formatting.Indented);
            return Ok(jsonString);
        }
        [HttpPost]
        [AllowAnonymous]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        public ActionResult<string> FakeApproval()
        {

            return Ok(
                "{\"ReferenceId\":\"126738e266f2c98\",\"StatusCode\":1,\"Errors\":[],\"QuotationNo\":\"114455222\",\"QuotationExpiryDate\":\"2024-04-13\",\"FirstPayment\":\"2024-10-22\",\"AdminFees\":100,\"LoanStartDate\":\"2024-07-13\",\"LoanEndDate\":\"2026-08-13\",\"InterestRateType\":\"true\",\"CreditCardFeatures\":\"1000نقطهترحيبية\",\"CreditCardType\":1,\"CreditCardName\":\"CreditCard\",\"CreditCardDescription\":\"PlatiniumCreditCard\",\"CreditCardFees\":[{\"PercentageValue\":\"3\",\"FeesCode\":\"1\",\"FeesValue\":\"10\"},{\"PercentageValue\":\"3\",\"FeesCode\":\"2\",\"FeesValue\":\"20\"},{\"PercentageValue\":\"3\",\"FeesCode\":\"3\",\"FeesValue\":\"30\"},{\"PercentageValue\":\"3\",\"FeesCode\":\"4\",\"FeesValue\":\"40\"},{\"PercentageValue\":\"3\",\"FeesCode\":\"5\",\"FeesValue\":\"50\"},{\"PercentageValue\":\"3\",\"FeesCode\":\"1\",\"FeesValue\":\"10\"},{\"PercentageValue\":\"3\",\"FeesCode\":\"6\",\"FeesValue\":\"60\"},{\"PercentageValue\":\"3\",\"FeesCode\":\"7\",\"FeesValue\":\"70\"},{\"PercentageValue\":\"3\",\"FeesCode\":\"8\",\"FeesValue\":\"80\"},{\"PercentageValue\":\"3\",\"FeesCode\":\"9\",\"FeesValue\":\"90\"}],\"Attachmentfromfinanceprovider\":[]}");
        }


        [HttpPost]
        [AllowAnonymous]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        public ActionResult<string> SubmitAttachment()
        {
            return Ok("{\"ReferenceId\":\"0f77bc96566346e\"," +
                "\"StatusCode\":\"1\" }");
        }


        #endregion


    }
}

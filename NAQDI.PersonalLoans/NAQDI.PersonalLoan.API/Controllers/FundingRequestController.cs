using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using CREDIT.Core.Global;
using CREDIT.Integration.Application.Services.Interfaces;
using CREDIT.PersonalLoan.API.Filters;
using CREDIT.PersonalLoan.Application.Services.Funding.Commands;
using CREDIT.PersonalLoan.Application.Services.Funding.Commands.CheckoutFunding;
using CREDIT.PersonalLoan.Application.Services.Funding.Commands.GetFunding;
using CREDIT.PersonalLoan.Application.Services.Funding.Queries;
using CREDIT.PersonalLoan.Application.Services.Funding.Queries.GeFundingFile;
using CREDIT.PersonalLoan.Application.Services.IBANClarification.Queries.GetIBANClarificationList;
using CREDIT.PersonalLoan.Application.Services.IBANClarification.Queries.GetIBANCodeName;
using CREDIT.PersonalLoan.Application.Services.UseCases;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System.Text.Json.Serialization;
using Newtonsoft.Json;
using CREDIT.Core.Dto.Integraion.Funding;
using CREDIT.Core.Enum;
using CREDIT.Core.Dto.Funding.Output;
using CREDIT.Application.DTO.Dto.IBANClarification.Output;
using CREDIT.Application.DTO.Dto.Funding.Input;
using CREDIT.Application.DTO.Dto.Funding.Output;
using CREDIT.Application.DTO.Dto.Attachment.Input;
using CREDIT.Application.DTO.Dto.Attachment.Output;
using System.Collections;
using System;
using Microsoft.IdentityModel.Tokens;
using Credit.Shared.Filters;
using CREDIT.PersonalLoan.Application.Services.Funding.Commands.RejectFunding;

namespace CREDIT.PersonalLoan.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class FundingRequestController : Controller
    { 
        private readonly GlobalInfo _globalInfo; 
        private readonly IMediator _mediator;

        public FundingRequestController(   
             GlobalInfo globalInfo, 
              IMediator mediator)
        {  
            _globalInfo = globalInfo; 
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
        public async Task GetAllInitialFundings(string clientId, string externalId, int initialProviderId, CancellationToken token)
        {
            //HttpContext.Response.Headers.CacheControl = "no-cache";
            //HttpContext.Response.Headers.Connection = "keep-alive";

            GetInitialFundingInputDto inputDto = new GetInitialFundingInputDto
            {
                ClientId = clientId,
                ExternalId = externalId
            };

            await _mediator.Send(new GetAllInitialFundingsCommand(inputDto), token);
            
        }

        [HttpGet("GetAllFinalFundings")]
        [ProducesResponseType(StatusCodes.Status200OK)]        
        [AppAuthorize]
        public async Task GetAllFinalFundings(string clientId, string externalId, int initialProviderId, CancellationToken token)
        {            
            //HttpContext.Response.Headers.CacheControl = "no-cache";
            //HttpContext.Response.Headers.Connection = "keep-alive";

            GetFundingInputDto inputDto = new GetFundingInputDto
            {
                ClientId = clientId,
                ExternalId = externalId,
                InitialProviderId = initialProviderId
            };
           
            await _mediator.Send(new GetAllFinalFundingCommand(inputDto), token);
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
            UpdateInitialFundingOutputDto output = await _mediator.Send(new  UpdateInitialFundingRequestCommand(input, Constants.ProductTypeId), token);
            return Ok(output);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize]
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
        public async Task<ActionResult<RejectFundingOutput>> RejectFunding(RejectFundingInput input, CancellationToken token)
        {
            RejectFundingOutput output = await _mediator.Send(new RejectFundingCommand(input), token);
     
            return Ok(output);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize]
        public async Task<ActionResult<SendOTPOutputDto>> SendOTP([FromBody] SendOtpInputDto input, CancellationToken token)
        {
            return Ok(await _mediator.Send(new  SendOtpCommand(input, Constants.ProductTypeId), token));
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize]
        public async Task<ActionResult<VerifyOTPOutputDto>> VerifyOtp(VerifyOTPInputDto input, CancellationToken token)
        {
            VerifyOTPOutputDto output = await _mediator.Send(new VerifyOtpCommand(input, Constants.ProductTypeId), token);
            return Ok(output);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize]
        public async Task<ActionResult<SubmitIBANOutputDto>> SubmitIban(SubmitIBANInputDto input, CancellationToken token)
        {
            SubmitIBANOutputDto output = await _mediator.Send(new SubmitIbanCommand(input), token); 
            //SubmitIBANOutputDto output = await _fundingService.SubmitIban(input, Constants.ProductTypeId, token);
            return Ok(output);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize]
        public async Task<ActionResult<CheckoutFundingOutputDto>> CheckoutFunding(CheckoutFundingInputDto input, CancellationToken token)
        {
            CheckoutFundingOutputDto output = await _mediator.Send(new CheckoutFundingCommand(input), token);
            //await _fundingService.CheckoutFunding(input, Constants.ProductTypeId,token);
            return Ok(output);
        }


        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize]
        public async Task<ActionResult<UploadAccountStatementOutputDto>> UploadAccountStatement(IFormFile file , string referenceId, CancellationToken token)
        {
            UploadAccountStatementOutputDto output =await _mediator.Send(new UploadAccountStatementCommand(file , referenceId ), token);
            return Ok(output);
        }


        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
		[AllowAnonymous]
		public async Task<ActionResult<CanGetFundingOutputDto>> CanGetFunding(CanGetFundingInputDto input, CancellationToken token)
        {
            CanGetFundingOutputDto output = await _mediator.Send(new CanGetFundingCommand(input),token);
            return Ok(output);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize]
        public async Task<ActionResult<UploadAttachmentOutputDto>> UploadFundingAttachment(List<UploadFundingAttachmentInputDto> input, CancellationToken token)
        {
            var output = await _mediator.Send(new UploadFundingFilesCommand(input, Constants.ProductTypeId), token);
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
"{\"referenceId\":\"bd06ererd4223sd\",\"statusCode\":\"1\",\"errors\":[],\"quotationNo\":\"58553362\",\"quotationExpiryDate\":\"2023-08-13\",\"maxLimitOfFinancing\":\"700000\",\"adminFees\":\"90\",\"loanStartDate\":\"2023-08-13\",\"loanEndDate\":\"2028-08-13\",\"annualInterest\":\"5\",\"amountFinancing\":\"200000\",\"totalAmountFinancing\":\"200090\",\"monthlyPayment\":\"4500\",\"profitRate\":\"8\",\"financePeriod\":\"5\",\"interestRateType\":\"true\",\"attachmentfromfinanceprovider\":[],\"attachmentToUploadByClient\":[{\"AttachmentCode\":\"1\",\"AttachmentNameAr\":\"test11\",\"AttachmentNameEn\":\"test11\"},{\"AttachmentCode\":\"2\",\"AttachmentNameAr\":\"test22\",\"AttachmentNameEn\":\"test22\"}],\"thereIsAccount\":\"true\",\"salaryAccount\":\"true\",\"requierdOpenAccount\":\"false\"}"
        );
        }


        [HttpPost]
        [AllowAnonymous]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        public ActionResult<string> AlrajhiQuotation()
        {
//            return Ok(
//"{\"referenceId\":\"bd06ererd4223sd\",\"statusCode\":\"2\",\"errors\":[]\"}"
//     );

            return Ok(
       "{\"referenceId\":\"bd06ererd4223sd\",\"statusCode\":\"1\",\"errors\":[],\"quotationNo\":\"58553362\",\"quotationExpiryDate\":\"2023-08-13\",\"maxLimitOfFinancing\":\"700000\",\"adminFees\":\"90\",\"loanStartDate\":\"2023-08-13\",\"loanEndDate\":\"2028-08-13\",\"annualInterest\":\"120\",\"amountFinancing\":\"200000\",\"totalAmountFinancing\":\"200090\",\"monthlyPayment\":\"4500\",\"profitRate\":\"8\",\"financePeriod\":\"5\",\"interestRateType\":\"true\",\"attachmentfromfinanceprovider\":[],\"attachmentToUploadByClient\":[{\"AttachmentCode\":\"1\",\"AttachmentNameAr\":\"test11\",\"AttachmentNameEn\":\"test11\"},{\"AttachmentCode\":\"2\",\"AttachmentNameAr\":\"test22\",\"AttachmentNameEn\":\"test22\"}],\"thereIsAccount\":\"true\",\"salaryAccount\":\"true\",\"requierdOpenAccount\":\"false\"}"
                );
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
                LoanStartDate = new System.DateTime(2024,7,10),
                LoanEndDate = new System.DateTime(2026,7,10),
                AnnualInterest = 4,
                AmountFinancing = 80000,
                TotalAmountFinancing = 80000,
                MonthlyPayment = 1200,
                ProfitRate = 70,
                FinancePeriod = 9,
                InterestRateType = true,
                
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
            //return Ok(
            //   "{\"ReferenceId\":\"126738e266f2c98\",\"StatusCode\":1,\"Errors\":[],\"QuotationNo\":\"1144558899\",\"QuotationExpiryDate\":\"2024-04-13\",\"MaxLimitOfFinancing\":2000000,\"AdminFees\":2000,\"LoanStartDate\":\"2024-07-10\",\"LoanEndDate\":\"2026-07-10\",\"AnnualInterest\":4,\"AmountFinancing\":80000,\"TotalAmountFinancing\":80000,\"MonthlyPayment\":1200,\"ProfitRate\":70,\"FinancePeriod\":9,\"InterestRateType\":\"true\",\"Attachment\":[{\"AttachmentCode\":1,\"AttachmentFileName\":\"https://www.africau.edu/images/default/sample.pdf\",\"AttachmentNameAr\":\"test.pdf\",\"AttachmentNameEn\":\"test.pdf\",\"AttachmentFile\":null}],\"attachmentToUploadByClient\":[{\"AttachmentCode\":\"1\",\"AttachmentNameAr\":\"test11\",\"AttachmentNameEn\":\"test11\"},{\"AttachmentCode\":\"2\",\"AttachmentNameAr\":\"test22\",\"AttachmentNameEn\":\"test22\"}],\"thereIsAccount\":\"false\",\"salaryAccount\":\"false\",\"requierdOpenAccount\":\"true\"}"
            //);
        }

        [HttpPost]
        [AllowAnonymous]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        public ActionResult<string> FakeApproval()
        {
            return Ok("{\"ReferenceId\":\"0f77bc96566346e\",\"StatusCode\":\"0\",\"Errors\":[]," +
                "\"TimeOfDeposited\":\"2023-01-14\",\"DueDate\":\"2023-01-14\",\"DownPayments\":" +
                "\"100\",\"FinalPayments\":\"100\",\"AmountFinancing\":\"100\",\"AnnualFees\":\"100\"," +
                "\"MonthlyPayment\":\"100\"," +
                "\"ProfitRate\":\"100\",\"FinancePeriod\":\"10\",\"InterestRateType\":\"true\",\"QuotationNo\":\"1\"}"
                );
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


        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize]
        public async Task<ActionResult<List<GetIBANClarificationListOutputDto>>> GetIBANClarificationList( CancellationToken token)
        {
            List<GetIBANClarificationListOutputDto> output = await _mediator.Send(new  GetIBANClarificationListQuery(),token);
            return Ok(output);
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize]
        public async Task<ActionResult<GetIBANClarificationListOutputDto>> GetIBANCodeName(string bankCode, CancellationToken token)
        {
            GetIBANClarificationListOutputDto output = await _mediator.Send(new GetIBANCodeNameQuery(bankCode), token);
            return Ok(output);
        }


    }
}

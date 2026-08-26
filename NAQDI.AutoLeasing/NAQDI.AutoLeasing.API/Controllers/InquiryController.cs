using CREDIT.Application.DTO.Dto.Inquiry.Input;
using CREDIT.Application.DTO.Dto.Inquiry.Output;
using CREDIT.AutoLeasing.API.Filters;
using CREDIT.AutoLeasing.Application;
using CREDIT.AutoLeasing.Application.Services.Inquiry.Commands.InitInquiryCommand;
using CREDIT.AutoLeasing.Application.Services.Inquiry.Commands.SubmitInquiry;
using CREDIT.AutoLeasing.Application.Services.Inquiry.Commands.UpdateInquiry;
using CREDIT.AutoLeasing.Application.Services.Inquiry.Queries.GetInquiryDetails;
using CREDIT.AutoLeasing.Application.Services.UseCases;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Nest;
using System;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.AutoLeasing.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [AppAuthorize]
    public class InquiryController : ControllerBase
    {
        private readonly IMediator _mediator;

        public InquiryController(IMediator mediator)
        {            
            _mediator = mediator;
        }


        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AllowAnonymous]
        public async Task<ActionResult<InitInquiryOutputDto>> InitInquiry(InitInquiryInputDto model, CancellationToken token)
        {
            if (model.isHijriClientDateOfBirth)
            {
                model.ClientDateOfBirth = ConvertHijriToGregorian(model.ClientDateOfBirth);

            }
            var output = await _mediator.Send(new InitInquiryCommand(model), token);
            //InitInquiryOutputDto output = await _inquiryService.InitInquiry(model, Constants.ProductTypeId,token);
            return Ok(output);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AllowAnonymous]
        public async Task<ActionResult<SubmitInquiryOutputDto>> SubmitInquiry(SubmitInquiryInputDto model, CancellationToken token)
        {
            if (model.isHijriClientDateOfBirth)
            {
                model.ClientDateOfBirth = ConvertHijriToGregorian(model.ClientDateOfBirth);

            }

            if (model.isHijriClientDateOfBirth) 
            {
                model.ClientDateOfBirth = ConvertHijriToGregorian(model.ClientDateOfBirth);
                
            }
            if (model.isHijriDateOfJoiningWork) 
            {
                model.DateOfJoiningWork = ConvertHijriToGregorian(model.DateOfJoiningWork);
                
            }
            if (model.isHijriOwnerDOB) 
            {
                model.OwnerDOB = ConvertHijriToGregorian(model.OwnerDOB);

            }
            if (model.isHijriSAQDate)
            {
                model.SAQDate = ConvertHijriToGregorian(model.SAQDate);

            }
            if (model.isHijriDriverDOB)
            {
                model.DriverDOB = ConvertHijriToGregorian(model.DriverDOB);
            }


            var output = await _mediator.Send(new SubmitInquiryCommand(model), token);
            //SubmitInquiryOutputDto output = await _inquiryService.SubmitInquiry(model, Constants.ProductTypeId , token);
            return Ok(output);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AllowAnonymous]
        public async Task<ActionResult<bool>> UpdateInquiry(UpdateInquiryDto model, CancellationToken token)
        {
            var output = await _mediator.Send(new UpdateInquiryCommand(model), token);
            return Ok(output);
        }


        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize]
        public async Task<ActionResult<SubmitInquiryOutputDto>> GetInquiryDetails(GetInquiryDetailsInputDto model, CancellationToken token)
        {
            var output = await _mediator.Send(new GetInquiryDetailsQuery(model), token);
            //InitInquiryOutputDto output = await _inquiryService.GetInquiryDetails(model, Constants.ProductTypeId, token);
            return Ok(output);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize]
        public async Task<ActionResult<AdditionalDriverOutputDto>> AddDriver(AdditionalDriverInputDto model, CancellationToken token)
        {
            if (model.isHijriDateOfBirth)
            {
                model.DateOfBirth = ConvertHijriToGregorian(model.DateOfBirth);

            }
            var output = await _mediator.Send(new AddDriverCommand(model), token);
            //AdditionalDriverOutputDto output = await _inquiryService.AddAdditionalDriver(model, Constants.ProductTypeId, token);
            return Ok(output);
        }


        public static string ConvertHijriToGregorian(string hijriDob)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(hijriDob))
                    return null;

                var parts = hijriDob.Split('-');

                if (parts.Length != 3)
                    return null;

                int day = int.Parse(parts[0]);
                int month = int.Parse(parts[1]);
                int year = int.Parse(parts[2]);

                var hijriCalendar = new HijriCalendar();

                DateTime gregorianDate = hijriCalendar.ToDateTime(
                    year, month, day,
                    0, 0, 0, 0);

                return gregorianDate.ToString("dd-MM-yyyy");
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, "Error converting Hijri DOB to Gregorian: {HijriDob}", hijriDob);
                return null;
            }
        }

    }
}

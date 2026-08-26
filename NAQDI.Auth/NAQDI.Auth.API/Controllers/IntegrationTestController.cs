using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using CREDIT.Auth.API.Filters;
using System.Threading.Tasks;
using System.Threading;
using CREDIT.Integration.Core.Dto.Integeration.Dakhlee.Input;
using CREDIT.Integration.Core.Dto.Integeration.Simah.InPut;
using CREDIT.Integration.Core.Dto.Integeration.MobileVerification.InPut;
using CREDIT.Integration.Application.Services.Interfaces;

namespace CREDIT.Auth.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class IntegrationTestController : ControllerBase
    {
        //private readonly IMobileVerificationService mobileService;
        private readonly IYakeenService yakeenService;
        private readonly IDakhleeService _dakhleeService;
        private readonly ISimahService _simahService;


        public IntegrationTestController(
            //IMobileVerificationService mobileVerificationService, 
            IYakeenService yakeenService , IDakhleeService dakhleeService
            , ISimahService simahService)
        {
            //mobileService = mobileVerificationService;
            this.yakeenService = yakeenService;
            _dakhleeService = dakhleeService;
            _simahService = simahService;
        }

        //[HttpPost]
        //[ProducesResponseType(StatusCodes.Status200OK)]
        //[Route("[action]")]
        //public async Task<ActionResult> TEST(CancellationToken token)
        //{
        //    await mobileService.VerifyMobileNumber(MobileVerificationInPutDTO.Create
        //   (
        //        id : "1086612983",
        //        mobile : "966556746182"
        //    ), token );
        //    return Ok();
        //}


        //[HttpPost]
        //[ProducesResponseType(StatusCodes.Status200OK)]
        //[Route("[action]")]
        //public async Task<ActionResult> YakeenTEST2(CancellationToken token )
        //{
          
        //    //return Ok(await yakeenService.SaudiOrNonSaudiByNin("1009344811", "1420-01"));
        //    //return Ok(await yakeenService.SaudiOrNonSaudiByNin("2086612910", "1420-01"));
        //    //return Ok(await yakeenService.SaudiOrNonSaudiAddressByNin("1009344811", "1420-01"));
        //    //return Ok(await yakeenService.SaudiOrNonSaudiAddressByNin("2088612910", "1420-01" , token ));

        //}


        //[HttpPost]
        //[ProducesResponseType(StatusCodes.Status200OK)]
        //[Route("[action]")]
        //public async Task<ActionResult> DakhleeTEST(CancellationToken token)
        //{

        //    //return Ok(await _dakhleeService.DakhleeGosi(new Core.Dto.Integeration.Dakhlee.Input.DakhleeInputDTO()
        //    //{ Nin = "1086612910", BirthDate = "1420-01-01" }));
        //    return Ok(await _dakhleeService.DakhleeGovernment(new DakhleeInputDTO()
        //    { Nin = "1106068164", BirthDate = "1420-01-01" }, token));


        //}

        //[HttpPost]
        //[ProducesResponseType(StatusCodes.Status200OK)]
        //[Route("[action]")]
        ////[AppAuthorize]
        //public async Task<ActionResult> SimahTEST(CancellationToken token)
        //{
        //    return Ok(await _simahService.GetClientSimahReport(new SimahInputDTO()
        //    {
        //        ClientId = "1009344811", ClientDOB = "10-10-1400" , Amount = 1000000 , TotalMonthlyIncome = 13000
        //    }, token)
        //        );


        //}

        //[HttpPost]
        //[ProducesResponseType(StatusCodes.Status200OK)]
        //[Route("[action]")] 
        //public async Task<ActionResult> BlackListUrl()
        //{
        //    return Ok("{\"ReferenceID\":\"23dr$567Gtf$\",\"StatusCode\":\"1\",\"IsTheUserOnBlacklist\":\"true\",\"Errors\":[]}");
        //}        
    }
}

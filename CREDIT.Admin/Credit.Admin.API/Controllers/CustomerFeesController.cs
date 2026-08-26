using Credit.Admin.Application.Dto.CustomerFeesDto;
using Credit.Admin.Application.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NQDI.Admin.API.Filters;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;


namespace NQDI.Admin.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //[AppAuthorize]
    public class CustomerFeesController : ControllerBase
    {
        private readonly ICustomerFees service;
        public CustomerFeesController(ICustomerFees service)
        {
            this.service = service;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
       [AppAuthorize(Permissions = "Finance")]
        public async Task<List<CustomerFeesDto>> GetAll(CancellationToken token)
        {
            return await service.GetAll(token);
        }
  
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize(Permissions = "Finance")]
        public async Task<bool> UpdateCustomerFees([FromBody] CustomerFeesDto request, CancellationToken token)
        {
            return await service.UpdateCustomerFees(request, token);
        }


  
    }
}

using Credit.Admin.Application.Dto.FinanceDto;
using CREDIT.Auth.Core.Dto.User;
using CREDIT.Auth.Core.Entities.User;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NQDI.Admin.API.Filters;
using NQDI.Admin.Application.Services.Interfaces;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;


namespace NQDI.Admin.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //[AppAuthorize]
    public class FinanceController : ControllerBase
	{
		private readonly IFinanceService service;
		public FinanceController(IFinanceService service)
		{
			this.service = service;
		}

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize(Permissions = "Finance")]
        public async Task<IList<FinanceUserDto>> GetAll([FromQuery] CancellationToken token)
        {
            return await service.GetAllFinanceUsers(token);
        }
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize(Permissions = "Finance")]
        public async Task<FinanceUser> GetFinanceUserById(CancellationToken token)
        {
            return await service.GetAllFinanceUsersByID(token);
        }
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize(Permissions = "Finance")]
        public async Task<bool> UpdateFinanceUserRole([FromBody] UpdateFinanceUserRoleDto request, CancellationToken token)
        {
            return await service.UpdateFinanceUserRole(request, token);
        }


        //[HttpGet]
        //[ProducesResponseType(StatusCodes.Status200OK)]
        //[Route("[action]")]
        //[AppAuthorize(Permissions = "Finance")]
        //public async Task<PagingResultDto<FinanceDto>> GetAll([FromQuery] FinancePagingInputDto pagingInputDto, CancellationToken token)
        //{
        //	return await service.GetAll(pagingInputDto, token);
        //}
        //[HttpPost]
        //[ProducesResponseType(StatusCodes.Status200OK)]
        //[Route("[action]")]
        //[AppAuthorize(Permissions = "Finance")]
        //public async Task<string> ExportAllToExcel([FromQuery] FinancePagingInputDto pagingInputDto, CancellationToken token)
        //{
        //	var file = await service.ExportAll(pagingInputDto, token);
        //	return "data:image/png;base64," + Convert.ToBase64String(file);
        //}
    }
}

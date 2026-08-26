using CREDIT.Core.Dto.NQDI.Provider;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NQDI.Admin.API.Filters;
using NQDI.Admin.Application.Dto;
using NQDI.Admin.Application.Dto.Notification;
using NQDI.Admin.Application.Services.Interfaces;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace NQDI.Admin.API.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	[AppAuthorize]
	public class ProviderController : ControllerBase
	{
		private readonly IProviderService service;
		public ProviderController(IProviderService service)
		{
			this.service = service;
		}
		[HttpGet]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[Route("[action]")]
		[AppAuthorize(Permissions = "Provider")]
		public async Task<PagingResultDto<ProviderDto>> GetAll([FromQuery] ProviderPagingInputDto pagingInputDto, CancellationToken token)
		{
			return await service.GetAll(pagingInputDto, token);
		}

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        [AppAuthorize(Permissions = "Provider")]
        public async Task<ProviderDto> AddNew([FromBody] ProviderDto providerDto, CancellationToken token)
        {
            return await service.Save(providerDto, token);
        }

        [HttpGet]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[Route("[action]")]
		[AppAuthorize(Permissions = "Provider")]
		public async Task<ProviderDto> GetProviderById(long id, CancellationToken token)
		{
			return await service.GetProviderById(id, token);
		}
		[HttpPost]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[Route("[action]")]
		[AppAuthorize(Permissions = "Provider")]
		public async Task<string> ExportAllToExcel([FromQuery] ProviderPagingInputDto pagingInputDto, CancellationToken token)
		{
			var file = await service.ExportAll(pagingInputDto, token);
			return "data:image/png;base64," + Convert.ToBase64String(file);
			// return File(file.FileContents, file.ContentType, file.FileName);
		}
		[HttpPost]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[Route("[action]")]
		[AppAuthorize(Permissions = "Provider")]
		public async Task<ProviderDto> ActivateDeactivate(long id, CancellationToken token)
		{
			return await service.ActivateDeactivate(id, token);
		}
		[HttpPost]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[Route("[action]")]
		[AppAuthorize(Permissions = "Provider")]
		public async Task<ProviderDto> Update(ProviderDto providerDto, CancellationToken token)
		{
			return await service.Update(providerDto, token);
		}
	}
}

//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;
//using NQDI.Admin.API.Filters;
//using NQDI.Admin.Application.Dto;
//using NQDI.Admin.Application.Dto.Notification;
//using NQDI.Admin.Application.Services.Interfaces;
//using System;
//using System.Threading;
//using System.Threading.Tasks;

//namespace NQDI.Admin.API.Controllers
//{
//	[Route("api/[controller]")]
//	[ApiController]
//	[AppAuthorize]
//	public class ServiceProviderLogController : ControllerBase
//	{
//		private readonly IServiceProviderLogService service;
//		public ServiceProviderLogController(IServiceProviderLogService service)
//		{
//			this.service = service;
//		}
//		[HttpGet]
//		[ProducesResponseType(StatusCodes.Status200OK)]
//		[Route("[action]")]
//		[AppAuthorize(Permissions = "ServiceProviderLog")]
//		public async Task<PagingResultDto<ServiceProviderLogDto>> GetAll([FromQuery] ServiceProviderLogPagingInputDto pagingInputDto, CancellationToken token)
//		{
//			return await service.GetAll(pagingInputDto, token);
//		}
//		[HttpPost]
//		[ProducesResponseType(StatusCodes.Status200OK)]
//		[Route("[action]")]
//		[AppAuthorize(Permissions = "ServiceProviderLog")]
//		public async Task<string> ExportAllToExcel([FromQuery] ServiceProviderLogPagingInputDto pagingInputDto, CancellationToken token)
//		{
//			var file = await service.ExportAll(pagingInputDto);
//			return "data:image/png;base64," + Convert.ToBase64String(file); 
//		}
//	}
//}

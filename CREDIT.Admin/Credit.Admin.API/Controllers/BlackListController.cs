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
//	public class BlackListController : ControllerBase
//	{
//		private readonly IBlackListService service;
//		public BlackListController(IBlackListService service)
//		{
//			this.service = service;
//		}
//		[HttpGet]
//		[ProducesResponseType(StatusCodes.Status200OK)]
//		[Route("[action]")]
//		[AppAuthorize(Permissions = "Invoice")]
//		public async Task<PagingInvoiceResultDto<BlackListDto>> GetAll([FromQuery] BlackListPagingInputDto pagingInputDto, CancellationToken token)
//		{
//			return await service.GetAll(pagingInputDto, token);
//		}
//		[HttpPost]
//		[ProducesResponseType(StatusCodes.Status200OK)]
//		[Route("[action]")]
//		[AppAuthorize(Permissions = "Invoice")]
//		public async Task<string> ExportAllToExcel([FromQuery] BlackListPagingInputDto pagingInputDto, CancellationToken token)
//		{
//			var result = await service.ExportAll(pagingInputDto, token);
//			return "data:image/png;base64," + Convert.ToBase64String(result);
//		}
//	}
//}

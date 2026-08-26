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
//	public class FinanceReportController : ControllerBase
//	{
//		private readonly IFinanceReportService service;
//		public FinanceReportController(IFinanceReportService service)
//		{
//			this.service = service;
//		}
//		[HttpGet]
//		[ProducesResponseType(StatusCodes.Status200OK)]
//		[Route("[action]")]
//		[AppAuthorize(Permissions = "FinanceReport")]
//		public async Task<PagingResultDto<FinanceReportDto>> GetAll([FromQuery] FinanceReportPagingInputDto pagingInputDto, CancellationToken token)
//		{
//			return await service.GetAll(pagingInputDto, token);
//		}
//		[HttpPost]
//		[ProducesResponseType(StatusCodes.Status200OK)]
//		[Route("[action]")]
//		[AppAuthorize(Permissions = "FinanceReport")]
//		public async Task<string> ExportAllToExcel([FromQuery] FinanceReportPagingInputDto pagingInputDto, CancellationToken token)
//		{
//			var file = await service.ExportAll(pagingInputDto, token);
//			return "data:image/png;base64," + Convert.ToBase64String(file);
//			//return File(file.FileContents, file.ContentType, file.FileName);
//		}
//	}
//}

//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;
//using System;
//using System.Threading.Tasks;
//using NQDI.Admin.Application.Dto.Notification;
//using System.Threading;
//using NQDI.Admin.Application.Services.Interfaces;
//using NQDI.Admin.API.Filters;
//using NQDI.Admin.Application.Dto;


//namespace NQDI.Admin.API.Controllers
//{
//	[Route("api/[controller]")]
//	[ApiController]
//	[AppAuthorize]
//	public class ErrorLogController : ControllerBase
//	{
//		private readonly IErrorLog ErrorLog;
//		public ErrorLogController(IErrorLog ErrorLog)
//		{
//			this.ErrorLog = ErrorLog;
//		}
//		[HttpGet]
//		[ProducesResponseType(StatusCodes.Status200OK)]
//		[Route("[action]")]
//		public async Task<PagingResultDto<ErrorLogDto>> GetErrorCounts([FromQuery] ErrorLogPagingInputDto pagingInputDto, CancellationToken token)
//		{
//			return await ErrorLog.GetErrorCounts(pagingInputDto, token);
//		}
//		[HttpGet]
//		[ProducesResponseType(StatusCodes.Status200OK)]
//		[Route("[action]")]
//		[AppAuthorize(Permissions = "ErrorLog")]
//		public async Task<PagingResultDto<ErrorLogDto>> GetAll([FromQuery] ErrorLogPagingInputDto pagingInputDto, CancellationToken token)
//		{
//			return await ErrorLog.GetAll(pagingInputDto, token);
//		}
//		[HttpPost]
//		[ProducesResponseType(StatusCodes.Status200OK)]
//		[Route("[action]")]
//		[AppAuthorize(Permissions = "ErrorLog")]
//		public async Task<string> ExportAllToExcel([FromQuery] ErrorLogPagingInputDto pagingInputDto, CancellationToken token)
//		{
//			var file = await ErrorLog.ExportAll(pagingInputDto);
//			return "data:image/png;base64," + Convert.ToBase64String(file); 
//		}
//	}
//}

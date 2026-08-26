//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;
//using NQDI.Dashboard.Application.Dto;
//using NQDI.Dashboard.Application.Dto.Notification;
//using NQDI.Dashboard.Application.Filters;
//using NQDI.Dashboard.Application.Services.Interfaces;
//using System;
//using System.Net.NetworkInformation;
//using System.Threading.Tasks;
//using NQDI.Admin.API.Filters;
//using NQDI.Admin.Application.Services.Interfaces;
//using NQDI.Admin.Application.Dto.Notification;
//using System.Threading;

//namespace NQDI.Admin.API.Controllers
//{
//	[Route("api/[controller]")]
//	[ApiController]
//	[AppAuthorize]
//	public class FinanceProviderLogController : ControllerBase
//	{
//		private readonly IFinanceProviderLog Finance;
//		public FinanceProviderLogController(IFinanceProviderLog Finance)
//		{
//			this.Finance = Finance;
//		}
//		[HttpGet]
//		[ProducesResponseType(StatusCodes.Status200OK)]
//		[Route("[action]")]
//		[AppAuthorize(Permissions = "FinanceProviderLog")]
//		public async Task<object> GetAll([FromQuery] FinanceProviderLogPagingInputDto pagingInputDto, CancellationToken token)
//		{ 
//			return await Finance.GetAll(pagingInputDto, token);
//		}
//		[HttpPost]
//		[ProducesResponseType(StatusCodes.Status200OK)]
//		[Route("[action]")]
//		[AppAuthorize(Permissions = "FinanceProviderLog")]
//		public async Task<string> ExportAllToExcel([FromQuery] FinanceProviderLogPagingInputDto pagingInputDto, CancellationToken token)
//		{
//			var file = await Finance.ExportAll(pagingInputDto, token);
//			return "data:image/png;base64," + Convert.ToBase64String(file); 
//		} 
//    }
//}

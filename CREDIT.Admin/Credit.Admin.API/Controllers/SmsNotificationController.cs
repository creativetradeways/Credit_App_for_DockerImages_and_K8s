using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NQDI.Admin.API.Filters;
using NQDI.Admin.Application.Dto;
using NQDI.Admin.Application.Dto.Notification;
using NQDI.Admin.Application.Services.Interfaces;
using NQDI.Admin.Core.IDto.Notification;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace NQDI.Admin.API.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	[AppAuthorize]
	public class SmsNotificationController : ControllerBase
	{
		private readonly ISmsNotificationService service;
		public SmsNotificationController(ISmsNotificationService service)
		{
			this.service = service;
		}
		[HttpGet]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[Route("[action]")]
		public async Task<PagingNotificationResultDto<SmsNotificationDto>> GetAll([FromQuery] SmsNotificationPagingInputDto dto, CancellationToken token)
		{
			return await service.GetAll(dto, token);
		}
		[HttpPost]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[Route("[action]")]
		public async Task<string> ExportAllToExcel([FromQuery] SmsNotificationPagingInputDto dto, CancellationToken token)
		{
			var file = await service.ExportAll(dto, token);
			return "data:image/png;base64," + Convert.ToBase64String(file);
		}
	}
}

//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;
//using System;
//using System.Collections.Generic;
//using System.Threading.Tasks;
//using System.Threading;
//using NQDI.Admin.Application.Dto.Notification;
//using NQDI.Admin.Application.Dto;
//using NQDI.Admin.Application.Services.Interfaces;
//using NQDI.Admin.API.Filters;

//namespace NQDI.Admin.API.Controllers
//{
//	[Route("api/[controller]")]
//	[ApiController]
//	[AppAuthorize]
//	public class MemberController : ControllerBase
//	{
//		private readonly IMemberService service;
//		public MemberController(IMemberService service)
//		{
//			this.service = service;
//		}
//		[HttpGet]
//		[ProducesResponseType(StatusCodes.Status200OK)]
//		[Route("[action]")]
//		[AppAuthorize(Permissions = "Member")]
//		public async Task<PagingResultDto<MemberDto>> GetAll([FromQuery] MemeberPagingInputDto pagingInputDto, CancellationToken token)
//		{
//			return await service.GetAll(pagingInputDto, token);
//		}
//		[HttpPost]
//		[ProducesResponseType(StatusCodes.Status200OK)]
//		[Route("[action]")]
//		[AppAuthorize(Permissions = "Member")]
//		public async Task<string> ExportAllToExcel([FromQuery] MemeberPagingInputDto pagingInputDto, CancellationToken token)
//		{
//			var file = await service.ExportAll(pagingInputDto, token);
//			return "data:image/png;base64," + Convert.ToBase64String(file);
//			//return File(file.FileContents, file.ContentType, file.FileName);
//		}
//		[HttpPost]
//		[ProducesResponseType(StatusCodes.Status200OK)]
//		[Route("[action]")]
//		[AppAuthorize(Permissions = "Member")]
//		public async Task<MemberDto> DisableEnable(string id, CancellationToken token)
//		{
//			return await service.DisableEnable(id, token);
//		}
//		[HttpGet]
//		[ProducesResponseType(StatusCodes.Status200OK)]
//		[Route("[action]")]
//		[AppAuthorize(Permissions = "Member")]
//		public async Task<List<SocialStatusDto>> GetMaritalStatusCodeLookup( CancellationToken token)
//		{
//			return await service.GetMaritalStatusCodeLookup(token);
//		}
//	}
//}

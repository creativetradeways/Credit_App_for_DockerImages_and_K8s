//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;
//using NQDI.Dashboard.Application.BaseServices.Interfaces;
//using NQDI.Dashboard.Application.Dto;
//using NQDI.Dashboard.Application.Dto.Auth;
//using NQDI.Dashboard.Application.Filters;
//using NQDI.Dashboard.Core.Entities.Auth;
//using System.Threading.Tasks;
//using NQDI.Dashboard.API.Filters;

//namespace NQDI.Admin.API.Controllers
//{
//	[Route("api/[controller]")]
//	[ApiController]
//	[AppAuthorize]
//	public class DepartmentController : ControllerBase
//	{
//		private readonly IService<Department, DepartmentDto, DepartmentDto> service;
//		public DepartmentController(IService<Department, DepartmentDto, DepartmentDto> service)
//		{
//			this.service = service;
//		}
//		[HttpGet]
//		[ProducesResponseType(StatusCodes.Status200OK)]
//		[Route("[action]")]
//		public async Task<PagingResultDto<DepartmentDto>> GetAll([FromQuery] PagingInputDto pagingInputDto)
//		{
//			return await service.GetAll(pagingInputDto);
//		}
//		[HttpGet]
//		[ProducesResponseType(StatusCodes.Status200OK)]
//		[Route("[action]")]
//		[AppAuthorize(Permissions = "Department")]
//		public async Task<DepartmentDto> Get(long id)
//		{
//			return await service.GetById(id);
//		}
//		[HttpPost]
//		[ProducesResponseType(StatusCodes.Status200OK)]
//		[Route("[action]")]
//		[AppAuthorize(Permissions = "Department.Create")]
//		public async Task<ActionResult<DepartmentDto>> Create([FromBody] DepartmentDto input)
//		{
//			return await service.Create(input);
//		}
//		[HttpPost]
//		[ProducesResponseType(StatusCodes.Status200OK)]
//		[Route("[action]")]
//		[AppAuthorize(Permissions = "Department.Update")]
//		public async Task Update([FromBody] DepartmentDto input)
//		{
//			await service.Update(input);
//		}
//		[HttpPost]
//		[ProducesResponseType(StatusCodes.Status200OK)]
//		[Route("[action]")]
//		[AppAuthorize(Permissions = "Department.Delete")]
//		public async Task Delete(long id)
//		{
//			await service.Delete(id);
//		}
//	}
//}

//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;
//using NQDI.Dashboard.Application.Dto;
//using NQDI.Dashboard.Application.Dto.Auth;
//using NQDI.Dashboard.Application.Filters;
//using NQDI.Dashboard.Application.Services.Interfaces;
//using System.Collections.Generic;
//using System.Threading.Tasks;
//using NQDI.Dashboard.API.Filters;

//namespace NQDI.Dashboard.API.Controllers
//{
//	[AppAuthorize]
//	[Route("api/[controller]")]
//	[ApiController] 
//	public class RoleController : ControllerBase
//	{
//		private readonly IRoleService roleService;
//		public RoleController(IRoleService roleService)
//		{
//			this.roleService = roleService;
//		}
//		[HttpGet]
//		[ProducesResponseType(StatusCodes.Status200OK)]
//		[Route("[action]")]
//		public async Task<PagingResultDto<RoleDto>> GetAll([FromQuery] PagingInputDto pagingInputDto)
//		{
//			return await roleService.GetAll(pagingInputDto);
//		}
//		[HttpGet]
//		[ProducesResponseType(StatusCodes.Status200OK)]
//		[Route("[action]")]
//		[AppAuthorize(Permissions = "Role")]		 
//		public async Task<RoleDto> Get(string id)
//		{ 
//			return await roleService.GetById(id);
//		}
//		[HttpPost]
//		[ProducesResponseType(StatusCodes.Status200OK)]
//		[Route("[action]")]
//		[AppAuthorize(Permissions = "Role.Create")]
//		public async Task<ActionResult<RoleDto>> Create([FromBody] RoleDto input)
//		{
//			return await roleService.Create(input);
//		}
//		[HttpPost]
//		[ProducesResponseType(StatusCodes.Status200OK)]
//		[Route("[action]")]
//		[AppAuthorize(Permissions = "Role.Update")]
//		public async Task Update([FromBody] RoleDto input)
//		{
//			await roleService.Update(input);
//		}
//		[HttpPost]
//		[ProducesResponseType(StatusCodes.Status200OK)]
//		[Route("[action]")]
//		[AppAuthorize(Permissions = "Role.Delete")]
//		public async Task Delete(string id)
//		{
//			await roleService.Delete(id);
//		}
//		[HttpGet]
//		[ProducesResponseType(StatusCodes.Status200OK)]
//		[Route("[action]")]
//		public async Task<IList<PermissionDto>> GetAllPermissions()
//		{
//			return await roleService.GetAllPermissions();
//		}
//		[HttpGet]
//		[ProducesResponseType(StatusCodes.Status200OK)]
//		[Route("[action]")]
//		public async Task<IList<PermissionTreeDto>> GetAllPermissionsTree()
//		{
//			return await roleService.GetAllPermissionsTree();
//		}
//	}
//}

//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;
//using NQDI.Dashboard.Application.Dto.Auth;
//using NQDI.Dashboard.Application.Filters;
//using NQDI.Dashboard.Application.Services;
//using NQDI.Dashboard.Application.Services.Interfaces;
//using System.Threading.Tasks;
//namespace NQDI.Admin.API.Controllers
//{
//	[Route("api/[controller]")]
//	[ApiController]
//	public class AuthenticateController : ControllerBase
//	{
//		//private readonly IAuthenticateService authenticateService;
//		private readonly IUserService userService;
//		public AuthenticateController(
//			//IAuthenticateService authenticateService,
//			IUserService userService
//			)
//		{
//			//this.authenticateService = authenticateService;
//			this.userService = userService;
//		}
//		//[HttpPost]
//		//[Route("[action]")]
//		//public async Task<ActionResult<TokenDto>> Login([FromBody] LoginDto model)
//		//{
//		//	return Ok(await authenticateService.Login(model));
//		//}
//		//[HttpGet]
//		//[ProducesResponseType(StatusCodes.Status200OK)]
//		//[Route("[action]")]
//		//[AppAuthorize]
//		//public async Task<SessionDto> GetUserSession()
//		//{
//		//	return await userService.GetUserSession();
//		//}
//		//[HttpPost]
//		//[ProducesResponseType(StatusCodes.Status200OK)]
//		//[Route("[action]")]
//		//public async Task<bool> TaskConfirmForgetPassword([FromBody] ForgetPasswordDto input)
//		//{
//		//	return await userService.ConfirmForgetPassword(input);
//		//}
//	}
//}

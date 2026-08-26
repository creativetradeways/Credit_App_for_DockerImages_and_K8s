using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NQDI.Admin.API.Filters;
using NQDI.Admin.Application.Dto;
using NQDI.Admin.Application.Dto.Notification;
using NQDI.Admin.Application.Services.Interfaces;
using NQDI.Admin.Core.IDto.Notification;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using NQDI.Admin.Application.Enums;
using Credit.Admin.Application.Services.Interfaces;
using Credit.Admin.Application.Dto.UserDataDto;

namespace NQDI.Admin.API.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	[AppAuthorize]
	public class UserDataController : ControllerBase
	{
		private readonly IUserDataService _service;
		public UserDataController(IUserDataService service)
		{
			this._service = service;
		}

		[HttpGet]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[Route("[action]")]		
		public async Task<UserMainDataDTO> GetUserData(string clientId, CancellationToken token)
		{
			if(string.IsNullOrEmpty(clientId) || clientId.Length != 10)
                throw new ArgumentNullException(nameof(clientId));	

            return await _service.GetUserDataByClientId(clientId, token);
		}
		
	}
}

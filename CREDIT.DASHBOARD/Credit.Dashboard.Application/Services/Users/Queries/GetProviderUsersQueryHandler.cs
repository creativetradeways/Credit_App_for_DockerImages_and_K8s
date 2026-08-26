using CREDIT.Application.DTO.Dto.Users.Output;
using CREDIT.Auth.Infrastructure.Identity;
using CREDIT.Core.Enum;
using CREDIT.Core.Global;
using DeviceDetectorNET;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Credit.Dashboard.Application.Services.Users.Queries
{
	public class GetProviderUsersQueryHandler : IRequestHandler<GetProviderUsersQuery, List<ProviderUsersOutputDto>>
	{
		private readonly IProviderUserManager _userManager;
		private readonly GlobalInfo _globalInfo;
		public GetProviderUsersQueryHandler(IProviderUserManager userManager, GlobalInfo globalInfo)
		{
			_userManager = userManager;
			_globalInfo = globalInfo;
		}

		public async Task<List<ProviderUsersOutputDto>> Handle(GetProviderUsersQuery request, CancellationToken token)
		{
			var loggedInUser = await _userManager.GetProviderUserByUserId(_globalInfo.UserId) ?? throw new AppException(ExceptionEnum.UserNotLoggedIn);
			if (!loggedInUser.ProviderId.HasValue)
				throw new AppException(ExceptionEnum.ProviderIdIsRequired);

			var users = await _userManager.GetProviderUsersBaseQuery(loggedInUser.ProviderId.Value)
				   .AsNoTracking()
				   .Select(x => new ProviderUsersOutputDto
				   {
					   Name = x.Name,
					   Email = x.Email,
					   PhoneNumber = x.PhoneNumber,
					   IsBlocked= x.IsBlocked,
					   ProductId = x.ProductId,
				   })
				   .ToListAsync(token);

			if (!users.Any())
				throw new AppException(ExceptionEnum.EmptyResponse);

			return users;
		}
	}

}


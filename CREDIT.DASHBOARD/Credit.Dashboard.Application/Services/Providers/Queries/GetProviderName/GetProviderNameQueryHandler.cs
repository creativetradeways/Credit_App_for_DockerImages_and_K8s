using CREDIT.Application.DTO.Dto.Providers.Output;
using CREDIT.Auth.Infrastructure.Identity;
using CREDIT.Core.Enum;
using CREDIT.Core.Global;
using CREDIT.Core.UnitOfWork;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace Credit.Dashboard.Application.Services.Providers.Queries
{
	public class GetProviderNameQueryHandler : IRequestHandler<GetProviderNameQuery, GetProviderNameDto>
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly GlobalInfo _globalInfo;
		private readonly IProviderUserManager _userManager;
		public GetProviderNameQueryHandler(IUnitOfWork unitOfWork, GlobalInfo globalInfo, IProviderUserManager userManager)
		{
			_unitOfWork = unitOfWork;
			_globalInfo = globalInfo;
			_userManager = userManager;
		}

		public async Task<GetProviderNameDto> Handle(GetProviderNameQuery request, CancellationToken token)
		{
			var loggedInUser = await _userManager.GetProviderUserByUserId(_globalInfo.UserId) ?? throw new AppException(ExceptionEnum.UserNotLoggedIn);
			if (!loggedInUser.ProviderId.HasValue)
				throw new AppException(ExceptionEnum.ProviderIdIsRequired);

			var provider = await _unitOfWork.Provider.GetById(loggedInUser.ProviderId.Value, token);
			if (provider == null)
			{
				throw new AppException(ExceptionEnum.ProviderNotFound);
			}
			var providerName = new GetProviderNameDto()
			{
				ProviderName = provider.NameEn
			};

			return providerName;
		}
	}
}

using CREDIT.Auth.Infrastructure.Identity;
using CREDIT.Core.Dto;
using CREDIT.Core.Entities.Dto;
using CREDIT.Core.Global;
using CREDIT.Core.UnitOfWork;
using MediatR;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ExceptionEnum = CREDIT.Core.Enum.ExceptionEnum;


namespace Credit.Dashboard.Application.Services.Contracts.Queries.GetContracts
{
	public class GetContractsListQueryHandler : IRequestHandler<GetContractsListQuery, List<ContractDTO>>
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly GlobalInfo _globalInfo;
		private readonly IProviderUserManager _userManager;

		public GetContractsListQueryHandler(IUnitOfWork unitOfWork, GlobalInfo globalInfo, IProviderUserManager userManager)
		{
			_unitOfWork = unitOfWork;
			_globalInfo = globalInfo;
			_userManager = userManager;
		}

		public async Task<List<ContractDTO>> Handle(GetContractsListQuery request, CancellationToken cancellationToken)
		{

			var loggedInUser = await _userManager.GetProviderUserByUserId(_globalInfo.UserId) ?? throw new AppException(ExceptionEnum.UserNotLoggedIn);

			if (!loggedInUser.ProviderId.HasValue)
				throw new AppException(ExceptionEnum.ProviderIdIsRequired);

			var contracts = await _unitOfWork.Agreement.GetContractsByProvider(loggedInUser.ProviderId, cancellationToken);
			if (contracts == null)
				throw new AppException(ExceptionEnum.EmptyResponse);

			return contracts;
		}
	}
}
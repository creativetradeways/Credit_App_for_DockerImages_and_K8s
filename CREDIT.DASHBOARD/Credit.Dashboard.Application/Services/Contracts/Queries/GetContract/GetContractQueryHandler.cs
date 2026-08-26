using CREDIT.Auth.Infrastructure.Identity;
using CREDIT.Core.Dto;
using CREDIT.Core.Entities.Dto;
using CREDIT.Core.Global;
using CREDIT.Core.UnitOfWork;
using MediatR;
using System.Threading;
using System.Threading.Tasks;
using ExceptionEnum = CREDIT.Core.Enum.ExceptionEnum;


namespace Credit.Dashboard.Application.Services.Contracts.Queries.GetContract
{
	public class GetContractQueryHandler : IRequestHandler<GetContractQuery, ContractDTO>
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly GlobalInfo _globalInfo;
		private readonly IProviderUserManager _userManager;

		public GetContractQueryHandler(IUnitOfWork unitOfWork, GlobalInfo globalInfo, IProviderUserManager userManager)
		{
			_unitOfWork = unitOfWork;
			_globalInfo = globalInfo;
			_userManager = userManager;
		}

		public async Task<ContractDTO> Handle(GetContractQuery request, CancellationToken cancellationToken)
		{

			var loggedInUser = await _userManager.GetProviderUserByUserId(_globalInfo.UserId) ?? throw new AppException(ExceptionEnum.UserNotLoggedIn);

			if (request.ReferenceId == null)
				throw new AppException(ExceptionEnum.ReferenceIdNotValid);

			var contract = await _unitOfWork.Agreement.GetContractByRefId(request.ReferenceId, cancellationToken);
			if (contract == null)
				throw new AppException(ExceptionEnum.EmptyResponse);
			
			return contract;
		}
	}
}

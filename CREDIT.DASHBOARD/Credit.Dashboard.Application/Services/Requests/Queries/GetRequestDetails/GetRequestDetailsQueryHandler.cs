using CREDIT.Auth.Infrastructure.Identity;
using CREDIT.Core.Dto;
using CREDIT.Core.Entities.Dto;
using CREDIT.Core.Global;
using CREDIT.Core.UnitOfWork;
using MediatR;
using System.Threading;
using System.Threading.Tasks;
using ExceptionEnum = CREDIT.Core.Enum.ExceptionEnum;


namespace Credit.Dashboard.Application.Services.Requests
{
	public class GetRequestDetailsQueryHandler : IRequestHandler<GetRequestDetailsQuery, ApprovementQueueDTO>
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly GlobalInfo _globalInfo;
		private readonly IProviderUserManager _userManager;

		public GetRequestDetailsQueryHandler(IUnitOfWork unitOfWork, GlobalInfo globalInfo, IProviderUserManager userManager)
		{
			_unitOfWork = unitOfWork;
			_globalInfo = globalInfo;
			_userManager = userManager;
		}

		public async Task<ApprovementQueueDTO> Handle(GetRequestDetailsQuery request, CancellationToken cancellationToken)
		{

			var loggedInUser = await _userManager.GetProviderUserByUserId(_globalInfo.UserId) ?? throw new AppException(ExceptionEnum.UserNotLoggedIn);

			if (request.ReferenceId == null)
				throw new AppException(ExceptionEnum.ReferenceIdNotValid);

			var loanRequests = await _unitOfWork.ApprovementQueue.GetRequestByReferenceIdAsync(request.ReferenceId, loggedInUser.ProductId ,cancellationToken);
			if (loanRequests == null)
				throw new AppException(ExceptionEnum.EmptyResponse);
			
			return loanRequests;
		}
	}
}

using CREDIT.Auth.Infrastructure.Identity;
using CREDIT.Core.Enum;
using CREDIT.Core.Global;
using CREDIT.Core.UnitOfWork;
using MediatR;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Dashboard.Application;

namespace Credit.Dashboard.Application.Services.CreditAssessments.Commands.DeleteProviderAcceptanceCriteria
{
	public class DeleteProviderAcceptanceCriteriaCommandHandler : IRequestHandler<DeleteProviderAcceptanceCriteriaCommand, bool>
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly GlobalInfo _globalInfo;
		private readonly IProviderUserManager _userManager;

		public DeleteProviderAcceptanceCriteriaCommandHandler(IUnitOfWork unitOfWork, GlobalInfo globalInfo, IProviderUserManager userManager)
		{
			_unitOfWork = unitOfWork;
			_globalInfo = globalInfo;
			_userManager = userManager;
		}
		public async Task<bool> Handle(DeleteProviderAcceptanceCriteriaCommand request, CancellationToken token)
		{
			var loggedInUser = await _userManager.GetProviderUserByUserId(_globalInfo.UserId) ?? throw new AppException(ExceptionEnum.UserNotLoggedIn);
			if (!loggedInUser.ProviderId.HasValue)
				throw new AppException(ExceptionEnum.ProviderIdIsRequired);

			if (_globalInfo.UserTypeId != Constants.ProviderAdminUser)
				throw new AppException(ExceptionEnum.UserMustBeAdmin);

			var result = await _unitOfWork.CreditAssessment.GetById(request.id, token);
			if (result == null)
				throw new AppException(ExceptionEnum.EmptyResponse);

			result.IsDeleted = true;
			await _unitOfWork.CreditAssessment.UpdateAsync(result, token);
			await _unitOfWork.CompleteAsync(token);
			return true;
		}
	}
}

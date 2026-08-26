using CREDIT.Core.Enum;
using CREDIT.Core.Global;
using CREDIT.Core.UnitOfWork;
using MediatR;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Dashboard.Application;
using CREDIT.Auth.Infrastructure.Identity;

namespace Credit.Dashboard.Application.Services.RacCriteria.Commands.DeleteRacCriteria
{
    public class DeleteRacCriteriaCommandHandler : IRequestHandler<DeleteRacCriteriaCommand, bool>
    {
        private readonly GlobalInfo _globalInfo;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IProviderUserManager _userManager;

        public DeleteRacCriteriaCommandHandler(GlobalInfo globalInfo, IUnitOfWork unitOfWork, IProviderUserManager userManager)
        {
            _globalInfo = globalInfo;
            _unitOfWork = unitOfWork;
            _userManager = userManager;
        }

        public async Task<bool> Handle(DeleteRacCriteriaCommand request, CancellationToken token)
        {
            var loggedInUser = await _userManager.GetProviderUserByUserId(_globalInfo.UserId) ?? throw new AppException(ExceptionEnum.UserNotLoggedIn);
            if (!loggedInUser.ProviderId.HasValue)
                throw new AppException(ExceptionEnum.ProviderIdIsRequired);

            if (_globalInfo.UserTypeId != Constants.ProviderAdminUser)
                throw new AppException(ExceptionEnum.UserMustBeAdmin);

            var racCriteria = await _unitOfWork.RacCriteria.GetByIdAsync(request.id, token);
            if (racCriteria == null || racCriteria.IsDeleted)
                throw new AppException(ExceptionEnum.ItemNotFound);

            if (racCriteria.ProviderId != loggedInUser.ProviderId.Value)
                throw new AppException(ExceptionEnum.ModelNotValid);

            // Soft delete
            racCriteria.IsDeleted = true;
            racCriteria.DeleteUserId = _globalInfo.UserId;

            await _unitOfWork.RacCriteria.UpdateAsync(racCriteria, token);
            await _unitOfWork.CompleteAsync(token);

            return true;
        }
    }
}

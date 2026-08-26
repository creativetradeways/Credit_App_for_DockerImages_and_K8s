using CREDIT.Auth.Core.Enum;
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
    public class GetRequestsListQueryHandler : IRequestHandler<GetRequestsListQuery, PagingOutput<ApprovementQueueDTO>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly GlobalInfo _globalInfo;
        private readonly IProviderUserManager _userManager;

        public GetRequestsListQueryHandler(IUnitOfWork unitOfWork, GlobalInfo globalInfo, IProviderUserManager userManager)
        {
            _unitOfWork = unitOfWork;
            _globalInfo = globalInfo;
            _userManager = userManager;
        }

        public async Task<PagingOutput<ApprovementQueueDTO>> Handle(GetRequestsListQuery request, CancellationToken cancellationToken)
        {
            var loggedInUser = await _userManager.GetProviderUserByUserId(_globalInfo.UserId) ?? throw new AppException(ExceptionEnum.UserNotLoggedIn);

            if (!loggedInUser.ProviderId.HasValue)
                throw new AppException(ExceptionEnum.ProviderIdIsRequired);

            var isAdmin =
                _globalInfo.UserTypeId == (int)UserTypeEnum.ProviderAdminUser
             || _globalInfo.UserTypeId == (int)UserTypeEnum.ProviderSalesManagerUser;

            var loanRequests = isAdmin
                ? await _unitOfWork.ApprovementQueue.GetRequestsByProviderIdAsync(
                    loggedInUser.ProviderId,
                    request.request.PageNumber,
                    request.request.PageSize,
                    request.request.OrderType,
                    request.request.OrderByField,
                    loggedInUser.ProductId,
                    cancellationToken)
                : await _unitOfWork.ApprovementQueue.GetRequestsByProviderUserIdAsync(
                    loggedInUser.ProviderId,
                    request.request.PageNumber,
                    request.request.PageSize,
                    request.request.OrderType,
                    request.request.OrderByField,
                    loggedInUser.ProductId,
                    cancellationToken);





            if (loanRequests == null)
                throw new AppException(ExceptionEnum.EmptyResponse);

            return loanRequests;
        }
    }
}

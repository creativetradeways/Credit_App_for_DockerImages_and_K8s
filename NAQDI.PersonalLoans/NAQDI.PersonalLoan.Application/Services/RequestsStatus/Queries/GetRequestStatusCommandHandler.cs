using CREDIT.Auth.Infrastructure.Identity;
using MediatR;
using System.Threading.Tasks;
using System.Threading;
using CREDIT.Core.UnitOfWork;
using CREDIT.Core.Global;
using CREDIT.Core.Enum;
using CREDIT.Application.DTO.Dto.Statistics.Output;

namespace CREDIT.PersonalLoan.Application.Services.RequestsStatus.Queries
{
    public class GetRequestStatusCommandHandler : IRequestHandler<GetRequestStatusCommand, RequestStatisticsResultOutput>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly GlobalInfo _globalInfo;
        private readonly IProviderUserManager _userManager;

        public GetRequestStatusCommandHandler(IUnitOfWork unitOfWork, GlobalInfo globalInfo, IProviderUserManager userManager)
        {
            _unitOfWork = unitOfWork;
            _globalInfo = globalInfo;
            _userManager = userManager;
        }

        public async Task<RequestStatisticsResultOutput> Handle(GetRequestStatusCommand filter, CancellationToken cancellationToken)
        {

            //var loggedInUser = await _userManager.GetProviderUserByUserId(_globalInfo.UserId) ?? 
                
                if(_globalInfo is null)
                throw new AppException(ExceptionEnum.UserNotLoggedIn);



            var statistics = await _unitOfWork.ApprovementQueue.GetRequestStatisticsByUserIDAsync(
            _globalInfo.UserId, 1, cancellationToken);

            if (statistics == null)
                throw new AppException(ExceptionEnum.EmptyResponse);

            var result = Mapper.MapperObject.Mapper.Map<RequestStatisticsResultOutput>(statistics);
            return result;
        }
    }
}

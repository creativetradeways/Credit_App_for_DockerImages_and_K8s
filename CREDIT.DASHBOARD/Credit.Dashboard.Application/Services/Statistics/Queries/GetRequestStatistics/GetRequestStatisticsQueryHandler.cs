using CREDIT.Auth.Infrastructure.Identity;
using MediatR;
using System.Threading.Tasks;
using System.Threading;
using CREDIT.Core.UnitOfWork;
using CREDIT.Core.Global;
using CREDIT.Core.Enum;
using CREDIT.Auth.Infrastructure.Migrations;
using System;
using CREDIT.Application.DTO.Dto.Statistics.Output;

namespace Credit.Dashboard.Application.Services.Statistics.Queries
{
	public class GetRequestStatisticsQueryHandler : IRequestHandler<GetRequestStatisticsQuery, RequestStatisticsResultOutput>
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly GlobalInfo _globalInfo;
		private readonly IProviderUserManager _userManager;

		public GetRequestStatisticsQueryHandler(IUnitOfWork unitOfWork, GlobalInfo globalInfo, IProviderUserManager userManager)
		{
			_unitOfWork = unitOfWork;
			_globalInfo = globalInfo;
			_userManager = userManager;
		}

		public async Task<RequestStatisticsResultOutput> Handle(GetRequestStatisticsQuery filter, CancellationToken cancellationToken)
		{

			var loggedInUser = await _userManager.GetProviderUserByUserId(_globalInfo.UserId) ?? throw new AppException(ExceptionEnum.UserNotLoggedIn);

			if (!loggedInUser.ProviderId.HasValue)
				throw new AppException(ExceptionEnum.ProviderIdIsRequired);

			var statistics= await _unitOfWork.ApprovementQueue.GetRequestStatisticsAsync(filter.filter.TimeFrame,
			filter.filter.TimeValue,
			filter.filter.StartDate,
			filter.filter.EndDate,
			loggedInUser.ProviderId.Value, cancellationToken);

			if (statistics == null)
				throw new AppException(ExceptionEnum.EmptyResponse);

			var result = Mapper.MapperObject.Mapper.Map<RequestStatisticsResultOutput>(statistics);
			return result;
		}
	}
}

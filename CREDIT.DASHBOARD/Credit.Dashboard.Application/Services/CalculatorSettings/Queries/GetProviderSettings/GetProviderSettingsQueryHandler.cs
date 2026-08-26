using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Application.DTO.Dto.CreditAssessment.Output;
using CREDIT.Auth.Infrastructure.Identity;
using CREDIT.Core.Dto.NQDI.Provider;
using CREDIT.Core.Enum;
using CREDIT.Core.Global;
using CREDIT.Core.UnitOfWork;
using MediatR;

namespace Credit.Dashboard.Application.Services.CalculatorSettings.Queries.GetProviderSettings
{
	public class GetProviderSettingsQueryHandler : IRequestHandler<GetProviderSettingsQuery, List<CalculatorSettingsDto>>
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly GlobalInfo _globalInfo;
		private readonly IProviderUserManager _userManager;

		public GetProviderSettingsQueryHandler(IUnitOfWork unitOfWork, GlobalInfo globalInfo, IProviderUserManager userManager)
		{
			_unitOfWork = unitOfWork;
			_globalInfo = globalInfo;
			_userManager = userManager;
		}

		public async Task<List<CalculatorSettingsDto>> Handle(GetProviderSettingsQuery request, CancellationToken token)
		{
			var loggedInUser = await _userManager.GetProviderUserByUserId(_globalInfo.UserId) ?? throw new AppException(ExceptionEnum.UserNotLoggedIn);

			if (!loggedInUser.ProviderId.HasValue)
				throw new AppException(ExceptionEnum.ProviderIdIsRequired);

			var result = await _unitOfWork.CalculatorSettings.GetCalculaterSettingsByProviderId(loggedInUser.ProviderId.Value, token);
			//if (result == null)
			//	throw new AppException(ExceptionEnum.EmptyResponse);

			//return Mapper.MapperObject.Mapper.Map<CalculatorSettingsDto>(result);

            return Mapper.MapperObject.Mapper.Map<List<CalculatorSettingsDto>>(result);

        }
	}
}

using CREDIT.Core.Entities.Providers;
using CREDIT.Core.Enum;
using CREDIT.Core.Global;
using CREDIT.Core.UnitOfWork;
using MediatR;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Dashboard.Application;
using CREDIT.Auth.Infrastructure.Identity;

namespace Credit.Dashboard.Application.Services.CreditAssessments.Commands
{
	public class UpdateForbiddenCountriesCmdHandler : IRequestHandler<UpdateForbiddenCountriesCmd, bool>
	{
		private readonly GlobalInfo _globalInfo;
		private readonly IUnitOfWork _unitOfWork;
		private readonly IProviderUserManager _userManager;

		public UpdateForbiddenCountriesCmdHandler(GlobalInfo globalInfo, IUnitOfWork unitOfWork, IProviderUserManager userManager)
		{
			_globalInfo = globalInfo;
			_unitOfWork = unitOfWork;
			_userManager = userManager;
		}

		public async Task<bool> Handle(UpdateForbiddenCountriesCmd request, CancellationToken token)
		{

			var loggedInUser = await _userManager.GetProviderUserByUserId(_globalInfo.UserId) ?? throw new AppException(ExceptionEnum.UserNotLoggedIn);
			if (!loggedInUser.ProviderId.HasValue)
				throw new AppException(ExceptionEnum.ProviderIdIsRequired);

			if (_globalInfo.UserTypeId != Constants.ProviderAdminUser)
				throw new AppException(ExceptionEnum.UserMustBeAdmin);

			var provider = await _unitOfWork.Provider.GetById(loggedInUser.ProviderId.Value, token);
			if (provider == null || loggedInUser.ProviderId.Value != provider.Id)
				throw new AppException(ExceptionEnum.ModelNotValid);


			var currentCoutries = await _unitOfWork.ProviderForbiddenCountry.FindAsync(x => x.ProviderId == loggedInUser.ProviderId.Value, token);
			await _unitOfWork.ProviderForbiddenCountry.DeleteAsync(currentCoutries, token);

			foreach (var country in request.countriesIds)
			{
				var providerForbiddenCountry = new ProviderForbiddenCountry
				{
					ProviderId = loggedInUser.ProviderId.Value,
					CountryId = country
				};
				await _unitOfWork.ProviderForbiddenCountry.AddAsync(providerForbiddenCountry, token);
			}

			await _unitOfWork.CompleteAsync(token);

			return true;
		}
	}
}
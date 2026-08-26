using CREDIT.Application.DTO.Dto.Lookup.Output;
using CREDIT.Core;
using CREDIT.Core.Helpers;
using CREDIT.Core.UnitOfWork;
using MediatR;

namespace CREDIT.Application.Lookups.Queries
{
	public class GetPersonalLoansProductQueryHandler : IRequestHandler<GetPersonalLoansProductQuery, List<LookupOutputDto>>
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly IRedisCacheService<List<LookupOutputDto>> _cacheService;
		private readonly AppSettingsConfiguration _settings;

		public GetPersonalLoansProductQueryHandler(
			 IUnitOfWork unitOfWork,
			IRedisCacheService<List<LookupOutputDto>> cacheService,
			AppSettingsConfiguration settings)
		{
			_unitOfWork = unitOfWork;
			_cacheService = cacheService;
			_settings = settings;
		}

		public async Task<List<LookupOutputDto>> Handle(GetPersonalLoansProductQuery request, CancellationToken cancellationToken)
		{
			return await _cacheService.GetOrCreateAsync(
				key: "GetPersonalLoansProductQuery_v1",
				factory: async () =>
				{

					var personalLoansProducts = await _unitOfWork.PersonalLoansProduct.GetAllWithNoTrackingAsync(cancellationToken);

					if (personalLoansProducts == null || !personalLoansProducts.Any())
					{
						Serilog.Log.Warning("No personal loan products found");
						return new List<LookupOutputDto>();
					}

					return personalLoansProducts.Select(personalLoanProduct => new LookupOutputDto
					{
						Id = personalLoanProduct.Id,
						NameAr = personalLoanProduct.NameAr ?? string.Empty,
						NameEn = personalLoanProduct.NameEn ?? string.Empty
					}).ToList();
				},
				expiration: TimeSpan.FromDays(_settings.RedisSettings.LookupsExpiration));
		}
	}
}

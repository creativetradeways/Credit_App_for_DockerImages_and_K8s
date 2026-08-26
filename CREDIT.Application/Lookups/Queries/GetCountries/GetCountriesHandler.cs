using CREDIT.Application.DTO.Dto.Lookup.Output;
using CREDIT.Core;
using CREDIT.Core.Global;
using CREDIT.Core.Helpers;
using CREDIT.Core.UnitOfWork;
using MediatR;

namespace CREDIT.Application.Lookups.Queries
{
	public class GetCountriesHandler : IRequestHandler<GetCountriesQuery, List<LookupOutputDto>>
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly GlobalInfo _globalInfo;
		private readonly IRedisCacheService<List<LookupOutputDto>> _cacheService;
		private readonly AppSettingsConfiguration _settings;

		public GetCountriesHandler(IUnitOfWork unitOfWork,
			GlobalInfo globalInfo, 
			IRedisCacheService<List<LookupOutputDto>> cacheService,
			AppSettingsConfiguration settings)
		{
			_unitOfWork = unitOfWork;
			_globalInfo = globalInfo;
			_cacheService = cacheService;
			_settings = settings;
		}

		public async Task<List<LookupOutputDto>> Handle(GetCountriesQuery request, CancellationToken cancellationToken)
		{
			var key = _globalInfo.LangIsArabic()
					? "GetCountriesQuery_Arabic_v1"
					: "GetCountriesQuery_English_v1";

			return await _cacheService.GetOrCreateAsync(
				key: key,
				factory: async () =>
				{
					var countries = await _unitOfWork.Country.GetAllWithNoTrackingAsync(cancellationToken);

					if (countries == null || !countries.Any())
					{
						return new List<LookupOutputDto>();
					}

					var orderedCountries = _globalInfo.LangIsArabic()
						? countries.OrderBy(x => x.NameAr).ToList()
						: countries.OrderBy(x => x.NameEn).ToList();

					return orderedCountries.Select(country => new LookupOutputDto
					{
						Id = country.Id,
						NameAr = country.NameAr ?? string.Empty,
						NameEn = country.NameEn ?? string.Empty
					}).ToList();
				},
				expiration: TimeSpan.FromDays(_settings.RedisSettings.LookupsExpiration));
		}
	}
}

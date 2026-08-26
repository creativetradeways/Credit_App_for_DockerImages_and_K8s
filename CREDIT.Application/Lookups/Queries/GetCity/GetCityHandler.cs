using CREDIT.Application.DTO.Dto.Lookup.Output;
using CREDIT.Core;
using CREDIT.Core.Helpers;
using CREDIT.Core.UnitOfWork;
using MediatR;

namespace CREDIT.Application.Lookups.Queries.GetCity
{
	public class GetCityHandler : IRequestHandler<GetCityQuery, List<LookupOutputDto>>
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly IRedisCacheService<List<LookupOutputDto>> _cacheService;
		private readonly AppSettingsConfiguration _settings;

		public GetCityHandler(IUnitOfWork unitOfWork,
			IRedisCacheService<List<LookupOutputDto>> cacheService,
			AppSettingsConfiguration settings)
		{
			_unitOfWork = unitOfWork;
			_cacheService = cacheService;
			_settings = settings;
		}

		public async Task<List<LookupOutputDto>> Handle(GetCityQuery request, CancellationToken cancellationToken)
		{
			var key = "GetCitiesQuery_v1";

			return await _cacheService.GetOrCreateAsync(
				key: key,
				factory: async () =>
				{
					var cities = await _unitOfWork.City.GetAllWithNoTrackingAsync(cancellationToken);

					if (cities == null || !cities.Any())
					{
						return new List<LookupOutputDto>();
					}

					return cities.Select(city => new LookupOutputDto
					{
						Id = city.Id,
						NameAr = city.NameAr ?? string.Empty,
						NameEn = city.NameEn ?? string.Empty
					}).ToList();
				},
				expiration: TimeSpan.FromDays(_settings.RedisSettings.LookupsExpiration));     
		}
	}
}

using CREDIT.Application.DTO.Dto.Lookup.Output;
using CREDIT.Core;
using CREDIT.Core.Helpers;
using CREDIT.Core.UnitOfWork;
using MediatR;

namespace CREDIT.Application.Lookups.Queries
{
	public class GetDwellingTypeHandler : IRequestHandler<GetDwellingTypeQuery, List<LookupOutputDto>>
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly IRedisCacheService<List<LookupOutputDto>> _cacheService;
		private readonly AppSettingsConfiguration _settings;

		public GetDwellingTypeHandler(IUnitOfWork unitOfWork, IRedisCacheService<List<LookupOutputDto>> cacheService, AppSettingsConfiguration settings)
		{
			_unitOfWork = unitOfWork;
			_cacheService = cacheService;
			_settings = settings;
		}
		public async Task<List<LookupOutputDto>> Handle(GetDwellingTypeQuery request, CancellationToken cancellationToken)
		{
			var key = "GetDwellingTypesQuery_v1";

			return await _cacheService.GetOrCreateAsync(
				key: key,
				factory: async () =>
				{
					var dwellingTypes = await _unitOfWork.DwellingType.GetAllWithNoTrackingAsync(cancellationToken);

					if (dwellingTypes == null || !dwellingTypes.Any())
					{
						return new List<LookupOutputDto>();
					}

					return dwellingTypes.Select(dwellingType => new LookupOutputDto
					{
						Id = dwellingType.Id,
						NameAr = dwellingType.NameAr ?? string.Empty,
						NameEn = dwellingType.NameEn ?? string.Empty
					}).ToList();
				},
				expiration: TimeSpan.FromDays(_settings.RedisSettings.LookupsExpiration));
		}
	}
}

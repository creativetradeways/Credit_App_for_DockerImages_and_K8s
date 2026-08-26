using CREDIT.Application.DTO.Dto.Lookup.Output;
using CREDIT.Core;
using CREDIT.Core.Helpers;
using CREDIT.Core.UnitOfWork;
using MediatR;

namespace CREDIT.Application.Lookups.Queries
{
	public class GetPropertyTypeHandler : IRequestHandler<GetPropertyTypeQuery, List<LookupOutputDto>>
	{
		private readonly IRedisCacheService<List<LookupOutputDto>> _cacheService;
		private readonly IUnitOfWork _unitOfWork;
		private readonly AppSettingsConfiguration _settings;
		public GetPropertyTypeHandler(IRedisCacheService<List<LookupOutputDto>> cacheService, IUnitOfWork unitOfWork, AppSettingsConfiguration settings)
		{
			_cacheService = cacheService;
			_unitOfWork = unitOfWork;
			_settings = settings;
		}

		public async Task<List<LookupOutputDto>> Handle(GetPropertyTypeQuery request, CancellationToken cancellationToken)
		{
			var key = "GetPropertyTypeQuery_v1";

			return await _cacheService.GetOrCreateAsync(
				key: key,
				factory: async () =>
				{
					var propertyTypes = await _unitOfWork.PropertyType.GetAllWithNoTrackingAsync(cancellationToken);

					if (propertyTypes == null || !propertyTypes.Any())
					{
						return new List<LookupOutputDto>();
					}

					return propertyTypes.Select(propertyType => new LookupOutputDto
					{
						Id = propertyType.Id,
						NameAr = propertyType.NameAr ?? string.Empty,
						NameEn = propertyType.NameEn ?? string.Empty
					}).ToList();
				},
				expiration: TimeSpan.FromDays(_settings.RedisSettings.LookupsExpiration));
		}
	}
}

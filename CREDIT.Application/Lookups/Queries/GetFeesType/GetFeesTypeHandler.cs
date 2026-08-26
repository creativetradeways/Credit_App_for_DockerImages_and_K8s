using CREDIT.Application.DTO.Dto.Lookup.Output;
using CREDIT.Core;
using CREDIT.Core.Helpers;
using CREDIT.Core.UnitOfWork;
using MediatR;

namespace CREDIT.Application.Lookups.Queries
{
	public class GetFeesTypeHandler : IRequestHandler<GetFeesTypeQuery, List<LookupOutputDto>>
	{
		private readonly IRedisCacheService<List<LookupOutputDto>> _cacheService;
		private readonly IUnitOfWork _unitOfWork;
		private readonly AppSettingsConfiguration _settings;

		public GetFeesTypeHandler(IRedisCacheService<List<LookupOutputDto>> cacheService, IUnitOfWork unitOfWork, AppSettingsConfiguration settings)
		{
			_cacheService = cacheService;
			_unitOfWork = unitOfWork;
			_settings = settings;
		}

		public async Task<List<LookupOutputDto>> Handle(GetFeesTypeQuery request, CancellationToken cancellationToken)
		{
			var key = "FeesType";

			return await _cacheService.GetOrCreateAsync(
				key: key,
				factory: async () =>
				{
					var feesTypes = await _unitOfWork.FeesType.GetAllWithNoTrackingAsync(cancellationToken);

					if (feesTypes == null || !feesTypes.Any())
					{
						return new List<LookupOutputDto>();
					}

					return feesTypes.Select(feesType => new LookupOutputDto
					{
						Id = feesType.Id,           
						NameAr = feesType.NameAr ?? string.Empty,  
						NameEn = feesType.NameEn ?? string.Empty  
					}).ToList();
				},
				expiration: TimeSpan.FromDays(_settings.RedisSettings.LookupsExpiration));
		}
	}
}

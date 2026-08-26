using CREDIT.Application.DTO.Dto.Lookup.Output;
using CREDIT.Core;
using CREDIT.Core.Helpers;
using CREDIT.Core.UnitOfWork;
using MediatR;

namespace CREDIT.Application.Lookups.Queries.GetSocialStatus
{
	public class GetSocialStatusHandler : IRequestHandler<GetSocialStatusQuery, List<LookupOutputDto>>
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly IRedisCacheService<List<LookupOutputDto>> _cacheService;
		private readonly AppSettingsConfiguration _settings;

		public GetSocialStatusHandler(IUnitOfWork unitOfWork,
			IRedisCacheService<List<LookupOutputDto>> cacheService,
			AppSettingsConfiguration settings)
		{
			_unitOfWork = unitOfWork;
			_cacheService = cacheService;
			_settings = settings;
		}

		public async Task<List<LookupOutputDto>> Handle(GetSocialStatusQuery request, CancellationToken cancellationToken)
		{
			var key = "GetSocialStatusQuery_v1";

			return await _cacheService.GetOrCreateAsync(
				key: key,
				factory: async () =>
				{
					var data = await _unitOfWork.SocialStatus.GetAllWithNoTrackingAsync(cancellationToken);

					if (data == null || !data.Any())
					{
						return new List<LookupOutputDto>();
					}

					return data.Select(x => new LookupOutputDto
					{
						Id = x.Id,
						NameAr = x.NameAr ?? string.Empty,
						NameEn = x.NameEn ?? string.Empty
					}).ToList();
				},
				expiration: TimeSpan.FromDays(_settings.RedisSettings.LookupsExpiration));     
		}
	}
}

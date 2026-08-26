using CREDIT.Application.DTO.Dto.Lookup.Output;
using CREDIT.Core;
using CREDIT.Core.Helpers;
using CREDIT.Core.UnitOfWork;
using MediatR;

namespace CREDIT.Application.Lookups.Queries
{
	internal class GetMilitaryJobTitleHandler : IRequestHandler<GetMilitaryJobTitleQuery, List<LookupOutputDto>>
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly IRedisCacheService<List<LookupOutputDto>> _cacheService;
		private readonly AppSettingsConfiguration _settings;

		public GetMilitaryJobTitleHandler(IUnitOfWork unitOfWork, IRedisCacheService<List<LookupOutputDto>> cacheService, AppSettingsConfiguration settings)
		{
			_unitOfWork = unitOfWork;
			_cacheService = cacheService;
			_settings = settings;
		}

		public async Task<List<LookupOutputDto>> Handle(GetMilitaryJobTitleQuery request, CancellationToken cancellationToken)
		{
			var key = "GetMilitaryJobTitlesQuery_v1";

			return await _cacheService.GetOrCreateAsync(
				key: key,
				factory: async () =>
				{
					var militaryJobTitles = await _unitOfWork.MilitaryJobTitle.GetAllWithNoTrackingAsync(cancellationToken);
					militaryJobTitles = militaryJobTitles.Where(x => x.IsActive == true).ToList();

					if (militaryJobTitles == null || !militaryJobTitles.Any())
					{
						return new List<LookupOutputDto>();
					}

					return militaryJobTitles.Select(militaryJobTitle => new LookupOutputDto
					{
						Id = militaryJobTitle.Id,
						NameAr = militaryJobTitle.NameAr ?? string.Empty,
						NameEn = militaryJobTitle.NameEn ?? string.Empty
					}).ToList();
				},
				expiration: TimeSpan.FromDays(_settings.RedisSettings.LookupsExpiration));
		}
	}
}

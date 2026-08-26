using CREDIT.Application.DTO.Dto.Lookup.Output;
using CREDIT.Core;
using CREDIT.Core.Helpers;
using CREDIT.Core.Repositories.Lookups;
using MediatR;

namespace CREDIT.Application.Lookups.Queries
{
	public class GetClientIdTypeHandler : IRequestHandler<GetClientIdTypeQuery, List<LookupOutputDto>>
	{
		private readonly IClientIdTypeRepository _clientIdTypeRepository;
		private readonly IRedisCacheService<List<LookupOutputDto>> _cacheService;
		private readonly AppSettingsConfiguration _settings;

		public GetClientIdTypeHandler(IClientIdTypeRepository clientIdTypeRepository,
			IRedisCacheService<List<LookupOutputDto>> cacheService,
			AppSettingsConfiguration settings)
		{
			_clientIdTypeRepository = clientIdTypeRepository;
			_cacheService = cacheService;
			_settings = settings;
		}

		public async Task<List<LookupOutputDto>> Handle(GetClientIdTypeQuery request, CancellationToken cancellationToken)
		{
			var key = "GetClientIdTypesQuery_Active_v1";

			return await _cacheService.GetOrCreateAsync(
				key: key,
				factory: async () =>
				{
					var clientIdTypes = await _clientIdTypeRepository.FindAsync(x => x.IsActive == true, cancellationToken);

					if (clientIdTypes == null || !clientIdTypes.Any())
					{
						return new List<LookupOutputDto>();
					}

					return clientIdTypes.Select(clientIdType => new LookupOutputDto
					{
						Id = clientIdType.Id,
						NameAr = clientIdType.NameAr ?? string.Empty,
						NameEn = clientIdType.NameEn ?? string.Empty
					}).ToList();
				},
				expiration: TimeSpan.FromDays(_settings.RedisSettings.LookupsExpiration));
		}
	}
}

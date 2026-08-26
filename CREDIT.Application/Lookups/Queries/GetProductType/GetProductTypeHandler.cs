using CREDIT.Application.DTO.Dto.Lookup.Output;
using CREDIT.Core;
using CREDIT.Core.Helpers;
using CREDIT.Core.Repositories.Lookups;
using MediatR;

namespace CREDIT.Application.Lookups.Queries
{
	public class GetProductTypeHandler : IRequestHandler<GetProductTypeQuery, List<LookupOutputDto>>
	{
		private readonly IProductTypeRepository _productTypeRepository;
		private readonly IRedisCacheService<List<LookupOutputDto>> _cacheService;
		private readonly AppSettingsConfiguration _settings;

		public GetProductTypeHandler(IProductTypeRepository productTypeRepository, 
			IRedisCacheService<List<LookupOutputDto>> cacheService, 
			AppSettingsConfiguration settings)
		{
			_productTypeRepository = productTypeRepository;
			_cacheService = cacheService;
			_settings = settings;
		}

		public async Task<List<LookupOutputDto>> Handle(GetProductTypeQuery request, CancellationToken cancellationToken)
		{
			var key = "GetProductTypeQuery_Active_v1";

			return await _cacheService.GetOrCreateAsync(
				key: key,
				factory: async () =>
				{
					var productTypes = await _productTypeRepository.FindAsync(
						x => x.IsActive == true,
						cancellationToken);

					if (productTypes == null || !productTypes.Any())
					{
						return new List<LookupOutputDto>();
					}

					return productTypes.Select(productType => new LookupOutputDto
					{
						Id = productType.Id,
						NameAr = productType.NameAr ?? string.Empty,
						NameEn = productType.NameEn ?? string.Empty
					}).ToList();
				},
				expiration: TimeSpan.FromDays(_settings.RedisSettings.LookupsExpiration));
		}
	}
}


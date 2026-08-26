using CREDIT.Application.DTO.Dto.Lookup.Output;
using CREDIT.Core;
using CREDIT.Core.Helpers;
using CREDIT.Core.Repositories.Lookups;
using CREDIT.Core.UnitOfWork;
using MediatR;

namespace CREDIT.Application.Lookups.Queries
{
	public class GetCreditCardsProductHandler : IRequestHandler<GetCreditCardsProductQuery, List<LookupOutputDto>>
	{
		private readonly IRedisCacheService<List<LookupOutputDto>> _cacheService;
		private readonly IUnitOfWork _unitOfWork;
		private readonly AppSettingsConfiguration _settings;
		public GetCreditCardsProductHandler(IRedisCacheService<List<LookupOutputDto>> cacheService,
			IUnitOfWork unitOfWork,
			AppSettingsConfiguration settings)
		{
			_cacheService = cacheService;
			_unitOfWork = unitOfWork;
			_settings = settings;
		}

		public async Task<List<LookupOutputDto>> Handle(GetCreditCardsProductQuery request, CancellationToken cancellationToken)
		{
			var key = "CreditCardsProduct";

			return await _cacheService.GetOrCreateAsync(
				key: key,
				factory: async () =>
				{
					var creditCards = await _unitOfWork.CreditCardsProduct.GetAllWithNoTrackingAsync(cancellationToken);

					if (creditCards == null || !creditCards.Any())
					{
						return new List<LookupOutputDto>();
					}

					return creditCards.Select(creditCard => new LookupOutputDto
					{
						Id = creditCard.Id,
						NameAr = creditCard.NameAr ?? string.Empty,
						NameEn = creditCard.NameEn ?? string.Empty
					}).ToList();
				},
				expiration: TimeSpan.FromDays(_settings.RedisSettings.LookupsExpiration));
		}
	}
}


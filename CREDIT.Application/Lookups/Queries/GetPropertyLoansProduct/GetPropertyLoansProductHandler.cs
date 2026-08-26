using CREDIT.Application.DTO.Dto.Lookup.Output;
using CREDIT.Core;
using CREDIT.Core.Helpers;
using CREDIT.Core.UnitOfWork;
using MediatR;

namespace CREDIT.Application.Lookups.Queries
{
	public class GetPropertyLoansProductHandler : IRequestHandler<GetPropertyLoansProductQuery, List<LookupOutputDto>>
	{
		private readonly IRedisCacheService<List<LookupOutputDto>> _cacheService;
		private readonly IUnitOfWork _unitOfWork;
		private readonly AppSettingsConfiguration _settings;
		public GetPropertyLoansProductHandler(IRedisCacheService<List<LookupOutputDto>> cacheService, IUnitOfWork unitOfWork, AppSettingsConfiguration settings)
		{
			_cacheService = cacheService;
			_unitOfWork = unitOfWork;
			_settings = settings;
		}

		public async Task<List<LookupOutputDto>> Handle(GetPropertyLoansProductQuery request, CancellationToken cancellationToken)
		{
			var key = "GetPropertyLoansProductQuery_v1";

			return await _cacheService.GetOrCreateAsync(
				key: key,
				factory: async () =>
				{
					var propertyLoans = await _unitOfWork.PropertyLoansProduct.GetAllWithNoTrackingAsync(cancellationToken);

					if (propertyLoans == null || !propertyLoans.Any())
					{
						return new List<LookupOutputDto>();
					}

					return propertyLoans.Select(propertyLoan => new LookupOutputDto
					{
						Id = propertyLoan.Id,
						NameAr = propertyLoan.NameAr ?? string.Empty,
						NameEn = propertyLoan.NameEn ?? string.Empty
					}).ToList();
				},
				expiration: TimeSpan.FromDays(_settings.RedisSettings.LookupsExpiration));
		}
	}
}

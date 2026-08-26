using CREDIT.Application.DTO.Dto.Lookup.Output;
using CREDIT.Core;
using CREDIT.Core.Helpers;
using CREDIT.Core.Repositories.Lookups;
using MediatR;

namespace CREDIT.Application.Lookups.Queries
{
	public class GetVehicleMakerHandler : IRequestHandler<GetVehicleMakerQuery, List<GetVehicleMakerOutputDto>>
	{
		private readonly IVehicleMakerRepository _vehicleMakerRepository;
		private readonly IRedisCacheService<List<GetVehicleMakerOutputDto>> _cacheService;
		private readonly AppSettingsConfiguration _settings;

		public GetVehicleMakerHandler(IVehicleMakerRepository vehicleMakerRepository, 
			IRedisCacheService<List<GetVehicleMakerOutputDto>> cacheService, 
			AppSettingsConfiguration settings)
		{
			_vehicleMakerRepository = vehicleMakerRepository;
			_cacheService = cacheService;
			_settings = settings;
		}

		public async Task<List<GetVehicleMakerOutputDto>> Handle(GetVehicleMakerQuery request, CancellationToken cancellationToken)
		{
			var key = "GetVehicleMakerQuery_v1";

			return await _cacheService.GetOrCreateAsync(
				key: key,
				factory: async () =>
				{
					var vehicleMakers = await _vehicleMakerRepository.GetAll(cancellationToken);

					if (vehicleMakers == null || !vehicleMakers.Any())
					{
						return new List<GetVehicleMakerOutputDto>();
					}

					List<GetVehicleMakerOutputDto> lst_makers = new List<GetVehicleMakerOutputDto>();
					lst_makers = vehicleMakers.Select(maker => new GetVehicleMakerOutputDto
					{
						Id = maker.Id,
						NameAr = maker.NameAr ?? string.Empty,
						NameEn = maker.NameEn ?? string.Empty,
						//VehicleModels = maker.VehicleModels.Select(model => new GetVehicleModelOutputDto
						//{
						//	Id = model.Id,
						//	NameAr = model.NameAr ?? string.Empty,
						//	NameEn = model.NameEn ?? string.Empty,
						//	IsActive = model.IsActive
						//}).ToList()
						VehicleSupplierId = maker.VehicleSupplierId,
						IsActive = maker.IsActive
					}).ToList();

					return lst_makers;
				},
				expiration: TimeSpan.FromDays(_settings.RedisSettings.LookupsExpiration));
		}
	}
}

using CREDIT.Application.DTO.Dto.Lookup.Output;
using CREDIT.Core;
using CREDIT.Core.Helpers;
using CREDIT.Core.Repositories.Lookups;
using MediatR;

namespace CREDIT.Application.Lookups.Queries
{
	public class GetVehicleModelHandler : IRequestHandler<GetVehicleModelQuery, List<GetVehicleModelOutputDto>>
	{
		private readonly IVehicleModelRepository _vehicleModelRepository;
		private readonly IRedisCacheService<List<GetVehicleModelOutputDto>> _cacheService;
		private readonly AppSettingsConfiguration _settings;

		public GetVehicleModelHandler(IVehicleModelRepository vehicleModelRepository,
			IRedisCacheService<List<GetVehicleModelOutputDto>> cacheService, 
			AppSettingsConfiguration settings)
		{
			_vehicleModelRepository = vehicleModelRepository;
			_cacheService = cacheService;
			_settings = settings;
		}

		public async Task<List<GetVehicleModelOutputDto>> Handle(GetVehicleModelQuery request, CancellationToken cancellationToken)
		{
			var key = "GetVehicleModelQuery_v1";

			return await _cacheService.GetOrCreateAsync(
				key: key,
				factory: async () =>
				{
					var vehicleModels = await _vehicleModelRepository.GetAllWithNoTrackingAsync(cancellationToken);

					if (vehicleModels == null || !vehicleModels.Any())
					{
						return new List<GetVehicleModelOutputDto>();
					}

                    List<GetVehicleModelOutputDto> lst_models = new List<GetVehicleModelOutputDto>();
                    lst_models = vehicleModels.Select(vehicleModel => new GetVehicleModelOutputDto
                    {
						Id = vehicleModel.Id,
						NameAr = vehicleModel.NameAr ?? string.Empty,
						NameEn = vehicleModel.NameEn ?? string.Empty,
						VehicleMakerId = vehicleModel.VehicleMakerId,
						IsActive = vehicleModel.IsActive
					}).ToList();

                    return lst_models;
                },
				expiration: TimeSpan.FromDays(_settings.RedisSettings.LookupsExpiration));
		}
	}
}

using CREDIT.Application.DTO.Dto.Lookup.Output;
using CREDIT.Core;
using CREDIT.Core.Helpers;
using CREDIT.Core.Repositories.Lookups;
using MediatR;

namespace CREDIT.Application.Lookups.Queries.GetVehicleMarketPlace
{
    public class GetVehicleMarketPlaceHandler : IRequestHandler<GetVehicleMarketPlaceQuery, List<GetVehicleMarketPlaceOutputDto>>
    {
        private readonly IVehicleMarketPlaceRepository _vehicleMarketPlaceRepository;
        private readonly IRedisCacheService<List<GetVehicleMarketPlaceOutputDto>> _cacheService;
        private readonly AppSettingsConfiguration _settings;


        public GetVehicleMarketPlaceHandler(IVehicleMarketPlaceRepository vehicleMarketPlaceRepository,
            IRedisCacheService<List<GetVehicleMarketPlaceOutputDto>> cacheService,
            AppSettingsConfiguration settings)
        {
            _vehicleMarketPlaceRepository = vehicleMarketPlaceRepository;
            _cacheService = cacheService;
            _settings = settings;
        }

        public async Task<List<GetVehicleMarketPlaceOutputDto>> Handle(GetVehicleMarketPlaceQuery request, CancellationToken cancellationToken)
        {
            var key = "GetVehicleMarketPlaceQuery_v1";

            return await _cacheService.GetOrCreateAsync(
                key: key,
                factory: async () =>
                {
                    var vehicleMarketPlaces = await _vehicleMarketPlaceRepository.GetAllWithNoTrackingAsync(cancellationToken);

                    if (vehicleMarketPlaces == null || !vehicleMarketPlaces.Any())
                    {
                        return new List<GetVehicleMarketPlaceOutputDto>();
                    }

                    return vehicleMarketPlaces.Select(vehicleMarketPlace => new GetVehicleMarketPlaceOutputDto
                    {
                        Id = vehicleMarketPlace.Id,
                        NameAr = vehicleMarketPlace.NameAr ?? string.Empty,
                        NameEn = vehicleMarketPlace.NameEn ?? string.Empty
                    }).ToList();
                },
                expiration: TimeSpan.FromDays(_settings.RedisSettings.LookupsExpiration));
        }
    }
}


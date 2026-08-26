using CREDIT.Application.DTO.Dto.Lookup.Output;
using CREDIT.Core;
using CREDIT.Core.Helpers;
using CREDIT.Core.Repositories.Lookups;
using MediatR;

namespace CREDIT.Application.Lookups.Queries.GetVehicleSupplier
{
    public class GetVehicleSupplierHandler : IRequestHandler<GetVehicleSupplierQuery, List<GetVehicleSupplierOutputDto>>
    {
        private readonly IVehicleSupplierRepository _vehicleSupplierRepository;
        private readonly IRedisCacheService<List<GetVehicleSupplierOutputDto>> _cacheService;
        private readonly AppSettingsConfiguration _settings;

        
        public GetVehicleSupplierHandler(IVehicleSupplierRepository vehicleSupplierRepository,
            IRedisCacheService<List<GetVehicleSupplierOutputDto>> cacheService,
            AppSettingsConfiguration settings)
        {
            _vehicleSupplierRepository = vehicleSupplierRepository;
            _cacheService = cacheService;
            _settings = settings;
        }

        public async Task<List<GetVehicleSupplierOutputDto>> Handle(GetVehicleSupplierQuery request, CancellationToken cancellationToken)
        {
            var key = "GetVehicleSupplierQuery_v1";

            return await _cacheService.GetOrCreateAsync(
                key: key,
                factory: async () =>
                {
                    var vehicleSuppliers = await _vehicleSupplierRepository.GetAllWithNoTrackingAsync(cancellationToken);

                    if (vehicleSuppliers == null || !vehicleSuppliers.Any())
                    {
                        return new List<GetVehicleSupplierOutputDto>();
                    }

                    return vehicleSuppliers.Select(vehicleSupplier => new GetVehicleSupplierOutputDto
                    {
                        Id = vehicleSupplier.Id,
                        NameAr = vehicleSupplier.NameAr ?? string.Empty,
                        NameEn = vehicleSupplier.NameEn ?? string.Empty
                    }).ToList();
                },
                expiration: TimeSpan.FromDays(_settings.RedisSettings.LookupsExpiration));
        }
    }
}

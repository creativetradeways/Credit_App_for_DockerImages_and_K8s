using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CREDIT.Application.DTO.Dto.Lookup.Output;
using CREDIT.Auth.Core.Helpers;
using CREDIT.Auth.Infrastructure.Identity;
using CREDIT.Core;
using CREDIT.Core.Entities.Lookups;
using CREDIT.Core.Global;
using CREDIT.Core.Repositories.Lookups;
using CREDIT.Core.UnitOfWork;
using MediatR;

namespace CREDIT.Application.Lookups.Queries.GetAllJobSectors
{
    public class GetAllJobSectorsHandler : IRequestHandler<GetAllJobSectorsQuery, List<LookupOutputDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IRedisCacheService<List<LookupOutputDto>> _cacheService;
        private readonly AppSettingsConfiguration _settings;
        public GetAllJobSectorsHandler(IUnitOfWork unitOfWork,
            IRedisCacheService<List<LookupOutputDto>> cacheService,
            AppSettingsConfiguration settings)
        {
            _unitOfWork = unitOfWork;
            _cacheService = cacheService;
            _settings = settings;
        }
        public async Task<List<LookupOutputDto>> Handle(GetAllJobSectorsQuery request, CancellationToken cancellationToken)
        {           
            var key = "GetAllJobSectorsQuery_v1";

            return await _cacheService.GetOrCreateAsync(
                key: key,
                factory: async () =>
                {
                    var jobSectors = await _unitOfWork.JobSector.GetAllWithNoTrackingAsync(cancellationToken);

                    if (jobSectors == null || !jobSectors.Any())
                    {
                        return new List<LookupOutputDto>();
                    }

                    return jobSectors.Select(jobSector => new LookupOutputDto
                    {
                        Id = jobSector.Id,
                        NameAr = jobSector.NameAr ?? string.Empty,
                        NameEn = jobSector.NameEn ?? string.Empty
                    }).ToList();
                },
                expiration: TimeSpan.FromDays(_settings.RedisSettings.LookupsExpiration));
        }
    }
}

using CREDIT.Application.DTO.Dto.Lookup.Output;
using CREDIT.Auth.Core.Entities.Identity;
using CREDIT.Auth.Infrastructure.Identity;
using CREDIT.Core;
using CREDIT.Core.Entities.Lookups;
using CREDIT.Core.Enum;
using CREDIT.Core.Global;
using CREDIT.Core.Helpers;
using CREDIT.Core.Repositories.Lookups;
using MediatR;

namespace CREDIT.Application.Lookups.Queries
{
	public class GetJobSectorHandler : IRequestHandler<GetJobSectorQuery, List<LookupOutputDto>>
	{
		private readonly IJobSectorRepository _jobSectorRepository;
		private readonly IProviderUserManager _userManager;
		private readonly IRedisCacheService<List<LookupOutputDto>> _cacheService;
		private readonly AppSettingsConfiguration _settings;
		private readonly GlobalInfo _globalInfo;

		public GetJobSectorHandler(IJobSectorRepository jobSectorRepository,
			IProviderUserManager userManager,
			IRedisCacheService<List<LookupOutputDto>> cacheService,
			AppSettingsConfiguration settings,
			GlobalInfo globalInfo)
		{
			_jobSectorRepository = jobSectorRepository;
			_userManager = userManager;
			_cacheService = cacheService;
			_settings = settings;
			_globalInfo = globalInfo;
		}

		public async Task<List<LookupOutputDto>> Handle(GetJobSectorQuery request, CancellationToken cancellationToken)
		{
			ApplicationUser<string> loggedInUser = null;
			bool? isSaudi = false;
			
			if (string.IsNullOrEmpty(request.ClientTypeId))
			{
                loggedInUser = await _userManager.GetProviderUserByUserId(_globalInfo.UserId)
                    ?? throw new AppException(ExceptionEnum.UserNotFound);

				if (loggedInUser.ClientId.StartsWith('1'))
					isSaudi = true;
				else if (loggedInUser.ClientId.StartsWith('2'))
					isSaudi = false;
				else
                     throw new AppException(ExceptionEnum.InvalidClientId);
                //throw new AppException(ExceptionEnum.ClientIdIsRequired);
            }
			else if(request.ClientTypeId != "0")
			{
				isSaudi = request.ClientTypeId.StartsWith('1');
			}
            else if (request.ClientTypeId == "0")
            {
				isSaudi = null;
            }

            string key;
			Func<Task<IList<JobSector>>> fetchJobSectors;


            if (isSaudi.HasValue == false)
            {
                key = "GetJobSectorsQuery_Saudi_v1";
                fetchJobSectors = () => _jobSectorRepository.FindAsync(
                    x => x.IsActive == true,
                    cancellationToken);
            }
            else if (isSaudi.Value) 
			{
				key = "GetJobSectorsQuery_Saudi_v1";
				fetchJobSectors = () => _jobSectorRepository.FindAsync(
					x => x.IsActive == true && x.IsSaudi == true,
					cancellationToken);
			}
			else
			{
				key = "GetJobSectorsQuery_Muqeem_v1";
				fetchJobSectors = () => _jobSectorRepository.FindAsync(
					x => x.IsActive == true && x.IsMuqeem == true,
					cancellationToken);
			}

			return await _cacheService.GetOrCreateAsync(
				key: key,
				factory: async () =>
				{
					var jobSectors = await fetchJobSectors();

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




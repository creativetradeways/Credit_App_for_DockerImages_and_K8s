using CREDIT.Application.DTO.Dto.Users.Output;
using CREDIT.Core.Global;
using CREDIT.Core.UnitOfWork;
using MediatR;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.PersonalLoan.Application.Services.Profile.Queries.ApplicationVersion.Queries
{
    public class GetApplicationVersionHandler : IRequestHandler<GetApplicationVersionQuery, ApplicationVersionDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly GlobalInfo _globalInfo;
        public GetApplicationVersionHandler(IUnitOfWork unitOfWork, GlobalInfo globalInfo)
        {
            this._unitOfWork = unitOfWork;
            this._globalInfo = globalInfo;
        }
        public async Task<ApplicationVersionDto> Handle(GetApplicationVersionQuery request, CancellationToken token)
        {
            ApplicationVersionDto output = new ApplicationVersionDto();
            var appVersions = await _unitOfWork.Version.GetAllAsync(token);
            output.Version = appVersions.FirstOrDefault(item => item.Platform.ToLower() == request.platform.ToLower()).VersionNumber ?? string.Empty;
            output.Url= appVersions.FirstOrDefault(item => item.Platform.ToLower() == request.platform.ToLower()).AppUrl ?? string.Empty;
            return output;
        }
    }
}

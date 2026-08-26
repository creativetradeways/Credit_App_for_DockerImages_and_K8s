using CREDIT.Core.Global;
using CREDIT.Core.UnitOfWork;
using MediatR;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.PersonalLoan.Application.Services.Profile.Queries.ApplicationVersion.Command
{


    public class UpdateApplicationVersionHandler : IRequestHandler<UpdateApplicationVersionQuery, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly GlobalInfo _globalInfo;
        public UpdateApplicationVersionHandler(IUnitOfWork unitOfWork, GlobalInfo globalInfo)
        {
            this._unitOfWork = unitOfWork;
            this._globalInfo = globalInfo;
        }
        public async Task<bool> Handle(UpdateApplicationVersionQuery request, CancellationToken token)
        {

            try
            {
                var appVersions = await _unitOfWork.Version.GetAllAsync(token);
                var selectedVersion = appVersions.FirstOrDefault(item => item.Platform.ToLower() == request.platform.ToLower());
                selectedVersion.VersionNumber = request.version;
                await _unitOfWork.CompleteAsync(token);
                return true;
            }
            catch (Exception ex) {
            return false;
            }
        }
    }
}

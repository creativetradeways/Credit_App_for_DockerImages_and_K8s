using CREDIT.Auth.Core.UnitOfWork;
using CREDIT.Auth.Infrastructure.Identity;
using CREDIT.Core.Global;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;
using ExceptionEnum = CREDIT.Core.Enum.ExceptionEnum;
namespace Credit.Dashboard.Application.Services.Users.Command
{
    public class UpdateProviderUserStatusQueryHandler
        : IRequestHandler<UpdateProviderUserStatusQuery, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly GlobalInfo _globalInfo;

        private readonly IProviderUserManager _userManager;
        private readonly ApplicationUserManager _user;
        public UpdateProviderUserStatusQueryHandler(
            IUnitOfWork unitOfWork,
            GlobalInfo globalInfo,
            IProviderUserManager userManager,
            ApplicationUserManager user)
        {
            _unitOfWork = unitOfWork;
            _globalInfo = globalInfo;
            _userManager = userManager;
            _user = user;
        }
        public async Task<bool> Handle(UpdateProviderUserStatusQuery request, CancellationToken token)
        {
            try
            {
                var user = await _userManager.GetProviderUserByEmail(request.request.Email)
                                 ?? throw new AppException(ExceptionEnum.UserNotFound);
                user.IsBlocked = request.request.Status.ToLower() == "inactive" ? true : false;
                await _user.UpdateAsync(user);
                await _unitOfWork.CompleteAsync(token);
                return true;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, "Error updating provider user status");
                throw;
            }
        }
    }
}

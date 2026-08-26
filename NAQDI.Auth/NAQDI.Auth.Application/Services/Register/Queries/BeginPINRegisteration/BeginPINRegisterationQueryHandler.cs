using CREDIT.Auth.Core;
using CREDIT.Auth.Core.Enum;
using CREDIT.Auth.Core.Global;
using CREDIT.Auth.Core.Helpers;
using CREDIT.Auth.Core.UnitOfWork;
using CREDIT.Auth.Infrastructure.Identity;
using CREDIT.Integration.Application.Services.Interfaces;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Auth.Application.Services.Register.Queries.BeginPINRegisteration
{
    public class BeginPINRegisterationQueryHandler : IRequestHandler<BeginPINRegisterationQuery, bool>
    {
        private readonly IApplicationUserManager _userManager;
        private readonly IUnitOfWork _unitOfWork;
        private readonly AuthAppSettingsConfiguration _settings;


        private readonly IAuthUtilities _utilities;
        private readonly IMediator _mediator;
        private readonly GlobalInfo _globalInfo;
        public BeginPINRegisterationQueryHandler(
              IApplicationUserManager userManager
            , IUnitOfWork unitOfWork
            , AuthAppSettingsConfiguration settings
            , IAuthSmsNotification smsProvider
            , IYakeenService YakeenService
            , IMobileVerificationService mobileVerificationService
            , IAuthUtilities utilities
            , IMediator mediator
            , GlobalInfo globalInfo
          )
        {
            _userManager = userManager;
            _unitOfWork = unitOfWork;
            _settings = settings;
            _utilities = utilities;
            _mediator = mediator;
            _globalInfo = globalInfo;
        }

        public async Task<bool> Handle(BeginPINRegisterationQuery request, CancellationToken token)
        {
            try
            {
                var user = await _userManager.GetUserByNin(request.request.ClientId.Trim());
                if (user == null)
                    throw new AppException(AuthExceptionEnum.UserNotFound);
                user.PinHash = request.request.PIN;
                await _unitOfWork.CompleteAsync(token);
                //if (pin.Length != 6 || !pin.All(char.IsDigit))
                //    throw new Exception("PIN must be 6 digits");

                //var hasher = new PasswordHasher<ApplicationUser>();
                //user.PinHash = hasher.HashPassword(user, pin);
                //user.PinEnabled = true;

                //user.PinFailedAttempts = 0;
                //user.PinLockoutEnd = null;

                //await _userManager.UpdateAsync(user);

                return true;
            }
            catch (Exception ex)
            { 
                return false;
            
            }

        }

    }
}

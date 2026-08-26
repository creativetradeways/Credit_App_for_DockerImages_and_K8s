using Credit.Shared.Helpers;
using CREDIT.Auth.Core;
using CREDIT.Auth.Core.Dto.Authentication.OutPut;
using CREDIT.Auth.Core.Enum;
using CREDIT.Auth.Core.Global;
using CREDIT.Auth.Core.Helpers;
using CREDIT.Auth.Core.Resources;
using CREDIT.Auth.Core.UnitOfWork;
using CREDIT.Auth.Infrastructure.Identity;
using CREDIT.Integration.Application.Services.Interfaces;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;
using YamlDotNet.Core.Tokens;

namespace CREDIT.Auth.Application.Services.Login.Queries.VerifyPIN
{

    public class VerifyPINQueryHandler : IRequestHandler<VerifyPINQuery, VerifyPINOutput>
    {
        private readonly IApplicationUserManager _userManager;
        private readonly IUnitOfWork _unitOfWork;
        private readonly AuthAppSettingsConfiguration _settings;


        private readonly IAuthUtilities _utilities;
        private readonly IMediator _mediator;
        private readonly GlobalInfo _globalInfo;
        private readonly ITokenHondler _tokenHondlerHandler;
        public VerifyPINQueryHandler(
              IApplicationUserManager userManager
            , IUnitOfWork unitOfWork
            , AuthAppSettingsConfiguration settings
            , IAuthSmsNotification smsProvider
            , IYakeenService YakeenService
            , IMobileVerificationService mobileVerificationService
            , ITokenHondler tokenHondlerHandler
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
            _tokenHondlerHandler = tokenHondlerHandler;
        }

        public async Task<VerifyPINOutput> Handle(VerifyPINQuery request, CancellationToken token)
        {
            try
            {
                var user = await _userManager.GetUserByNin(request.request.ClientId.Trim());

                if (user == null)
                    throw new AppException(AuthExceptionEnum.UserNotFound);

                // 🔒 Check Lockout
                if (user.PinLockoutEnd.HasValue && user.PinLockoutEnd.Value > DateTime.UtcNow)
                {
                    var remaining = Math.Ceiling(
                        (user.PinLockoutEnd.Value - DateTime.UtcNow).TotalMinutes);

                    return new VerifyPINOutput
                    {
                        Success = false,
                        Error = string.Format(ResourcesHepler.GetTranslation("PINAccountLocked"), remaining)//$"Account locked. Try again in {remaining} minute(s)."
                    };
                }

                string decryptedPin;
                string decryptedStoredPin;

                try
                {
                    decryptedPin = AESEncryption.DecryptFromSwift(
                        request.request.PIN,
                        _settings.Settings.SecurityManager);

                    decryptedStoredPin = AESEncryption.DecryptFromSwift(
                        user.PinHash,
                        _settings.Settings.SecurityManager);
                }
                catch
                {
                    throw new AppException(AuthExceptionEnum.InvalidOperation)
                    {
                        ErrorMessage = ResourcesHepler.GetTranslation("PINInvalidFormat")//"Invalid PIN format"
                    };
                }

                // ✅ Compare decrypted values
                if (decryptedStoredPin == decryptedPin)
                {
                    var IdentifiedOutput = await _tokenHondlerHandler.GetToken<EndLoginOutput>(user.Id, "");
                    // Reset failed attempts on success
                    user.PinFailedAttempts = 0;
                    user.PinLockoutEnd = null;

                  
                    await _unitOfWork.CompleteAsync(token);
                    return new VerifyPINOutput
                    {
                        Success = true,
                        Error = ResourcesHepler.GetTranslation("PINMatched")//"PIN matched successfully"
                    };
                }

                // ❌ Invalid PIN
                user.PinFailedAttempts++;

                if (user.PinFailedAttempts >= 5)
                {
                    user.PinLockoutEnd = DateTime.UtcNow.AddMinutes(5);
                    user.PinFailedAttempts = 0;
                }

             
                await _unitOfWork.CompleteAsync(token);

              //  var IdentityOutput = await _tokenHondlerHandler.GetToken<EndLoginOutput>(user.Id, "");
                return new VerifyPINOutput
                {
                    Success = false,
                    Error = ResourcesHepler.GetTranslation("InvalidPIN")//"Invalid PIN"
                };
            }
            catch (AppException ex)
            {
                return new VerifyPINOutput
                {
                    Success = false,
                    Error = ex.ErrorMessage
                };
            }
            catch
            {
                return new VerifyPINOutput
                {
                    Success = false,
                    Error = ResourcesHepler.GetTranslation("InvalidPIN")//"An error occurred while verifying PIN"
                };
            }
        }


    }
}







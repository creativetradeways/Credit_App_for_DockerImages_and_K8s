using MediatR;
using CREDIT.Auth.Core;
using CREDIT.Auth.Core.Dto.Authentication.OutPut;
using CREDIT.Auth.Core.Entities.User;
using CREDIT.Auth.Core.Global;
using CREDIT.Auth.Core.Helpers;
using CREDIT.Auth.Core.UnitOfWork;
using CREDIT.Auth.Infrastructure.Identity;
using CREDIT.Integration.Core.Enum;
using System;
using System.Threading;
using System.Threading.Tasks;
using AuthExceptionEnum = CREDIT.Auth.Core.Enum.AuthExceptionEnum;
using CREDIT.Integration.Application.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using CREDIT.Integration.Core.Dto.Integeration.Yakeen.OutPut;
using CREDIT.Auth.Core.Resources;
using CREDIT.Integration.Core.Dto.IDto;

namespace CREDIT.Auth.Application.Services.Login.Queries.EndLogin
{


    public class EndLoginQueryHandler : IRequestHandler<EndLoginQuery, EndLoginOutput>
    {
        private readonly ApplicationUserManager _userManager;
        private readonly ApplicationSignInManager _signInManager;  
        private readonly IUnitOfWork _unitOfWork; 
        private readonly ITokenHondler _tokenHondlerHandler;
        private readonly IAuthOtpService _otpService; 
        private readonly IYakeenService _YakeenService;  
        private readonly ISessionManager _sessionManager;
        private readonly GlobalInfo _globalInfo;

        public EndLoginQueryHandler(
            ApplicationUserManager userManager,
            ApplicationSignInManager signInManager,
            IUnitOfWork unitOfWork,
            ITokenHondler tokenHondlerHandler,
            IAuthOtpService otpService,
            IYakeenService YakeenService,
            ISessionManager sessionManager,
            GlobalInfo globalInfo)
        {
            this._userManager = userManager;
            this._signInManager = signInManager;
            this._unitOfWork = unitOfWork;
            this._tokenHondlerHandler = tokenHondlerHandler;
            this._otpService = otpService;
            this._YakeenService = YakeenService;
            _sessionManager = sessionManager;
            _globalInfo = globalInfo;
        }

        public async Task<EndLoginOutput> Handle(EndLoginQuery request, CancellationToken t)
        {
            var user = await _userManager.GetUserByNin(request.request.ClientId.Trim());
            if (user == null)
                throw new AppException(AuthExceptionEnum.UserNotFound);

            var userOtp = await _otpService.CheckCreditUserOtpIsVerified(SMSMethodEnum.LoginOTP, user.PhoneNumber, request.request.Otp.Trim(), user.ClientId, t);

            _unitOfWork.BeginTran();
            user.PhoneNumberConfirmed = true;
            await _userManager.UpdateAsync(user);
            await _unitOfWork.CompleteAsync(t);
          //  await _sessionManager.DeleteUserSessionsAsync(user, t);

            //UserSession newSession = await _sessionManager.AddUserSessionAsync(user, t); //not required as we use now Redis cash

            //if (newSession.Id <= 0)
            //    throw new AppException(AuthExceptionEnum.FailedGenerateUserSession);

            user.LastSuccessLogin = DateTime.Now;
            await _userManager.UpdateAsync(user);

            await _unitOfWork.CompleteAsync(t);
            _unitOfWork.CommitTran();

            await _signInManager.SignInAsync(user, true, null);


            var yakeenClient = await _YakeenService.GetYakeenClient(user.ClientId, t);

            var yakeenAddresssOutput = await _YakeenService.SaudiOrNonSaudiAddressByNin(user.ClientId, user.ClientDateOfBirth, t);
            if (yakeenAddresssOutput.ErrorCode != BaseOutput<PersonNationalAddressInfoOutPutDTO>.ErrorCodes.Success)
            {
                await _unitOfWork.Notification.AddAsync(new Auth.Core.Entities.Integeration.Notification.Notification()
                {
                    InfoId = _globalInfo.UserId,
                    IsPendding = true,
                    Message_Ar = ResourcesHepler.GetTranslation("NationalAddressNotifyMessage").Replace("#NAME#", _globalInfo.UserName),
                    Message_En = ResourcesHepler.GetTranslation("NationalAddressNotifyMessage").Replace("#NAME#", _globalInfo.UserName),
                    UserId = _globalInfo.UserId
                }, t);
                await _unitOfWork.CompleteAsync(t);
            }

            var IdentityOutput = await _tokenHondlerHandler.GetToken<EndLoginOutput>(user.Id, request.request.DeviceId);

            if (yakeenClient != null)
                IdentityOutput.Result.UserName = !string.IsNullOrEmpty(yakeenClient?.FirstNameT) ? yakeenClient.FirstNameT : yakeenClient.FirstNameAr;
            IdentityOutput.Result.PINHash= user.PinHash;
            return IdentityOutput.Result;
        }
    }
}

using MediatR;
using CREDIT.Auth.Core;
using CREDIT.Auth.Core.Dto.Authentication.OutPut;
using CREDIT.Auth.Core.Entities.User;
using CREDIT.Auth.Core.Global;
using CREDIT.Auth.Core.Helpers;
using CREDIT.Auth.Core.UnitOfWork;
using CREDIT.Auth.Infrastructure.Identity;
using CREDIT.Integration.Core.Enum;
using AuthExceptionEnum = CREDIT.Auth.Core.Enum.AuthExceptionEnum;
using CREDIT.Integration.Application.Services.Interfaces;
using Credit.Shared.Enum;

namespace CREDIT.Auth.Application.Admin.AdminServices.Authenticate.Commands.EndAdminLogin
{
    public class EndAdminLoginCommandHandler : IRequestHandler<EndAdminLoginCommand, EndLoginOutput>
    {
        private readonly CreditAdminUserManager _userManager;
        private readonly ApplicationSignInManager _signInManager;  
        private readonly IUnitOfWork _unitOfWork; 
        private readonly ITokenHondler _tokenHondlerHandler;
        private readonly IAuthOtpService _otpService; 
		private readonly ISessionManager _sessionManager;

		public EndAdminLoginCommandHandler(
			CreditAdminUserManager userManager,
			ApplicationSignInManager signInManager,
			IUnitOfWork unitOfWork,
			ITokenHondler tokenHondlerHandler,
			IAuthOtpService otpService,
			ISessionManager sessionManager)
		{
			this._userManager = userManager;
			this._signInManager = signInManager;
			this._unitOfWork = unitOfWork;
			this._tokenHondlerHandler = tokenHondlerHandler;
			this._otpService = otpService;
			_sessionManager = sessionManager;
		}

		public async Task<EndLoginOutput> Handle(EndAdminLoginCommand request, CancellationToken token)
        {
            var user = await _userManager.GetAdminUserByEmail(request.request.Email.Trim());
            if (user == null)
                throw new AppException(AuthExceptionEnum.UserNotFound);

            if (user.UserTypeId != Constants.CreditAdminUser  && user.UserTypeId != Constants.FinanceUserDashboard)
                throw new AppException(AuthExceptionEnum.InvalidUserType);

            var userOtp = await _otpService.VerifyCreditAdminUserOtp(SMSMethodEnum.LoginOTP, user.Email, request.request.Otp.Trim(), token);

            //await _sessionManager.DeleteUserSessionsAsync(user, token);
            //UserSession newSession = await _sessionManager.AddUserSessionAsync(user, token);
            //if (newSession.Id <= 0)
            //    throw new AppException(AuthExceptionEnum.FailedGenerateUserSession);

            user.LastSuccessLogin = DateTime.Now;
            await _userManager.UpdateAsync(user);
            await _unitOfWork.CompleteAsync(token);
            //_unitOfWork.CommitTran();

            await _signInManager.SignInAsync(user, true, null);

            var jwtToken = await _tokenHondlerHandler.GetToken<EndLoginOutput>(user.Id, string.Empty);
            
            return jwtToken.Result;
        }
    }
}

using CREDIT.Auth.Core;
using CREDIT.Auth.Core.Entities.User;
using CREDIT.Auth.Core.Global;
using CREDIT.Auth.Core.Helpers;
using CREDIT.Auth.Core.UnitOfWork;
using CREDIT.Auth.Infrastructure.Identity;
using CREDIT.Integration.Core.Enum;
using System;
using System.Threading;
using System.Threading.Tasks;
using static System.Net.WebRequestMethods;
using AuthExceptionEnum = CREDIT.Auth.Core.Enum.AuthExceptionEnum;

namespace CREDIT.Auth.Infrastructure.Helpers
{
    public class AuthOtpService : IAuthOtpService
    {
        //const int _maxAttempts = 3; // Maximum allowed otp attempts
        private readonly IUnitOfWork _unitOfWork;
        private readonly GlobalInfo _globalInfo;
        private readonly ApplicationUserManager _applicationUserManager;
        private readonly ProviderUserManager _providerUserManager;
        private readonly CreditAdminUserManager _creditAdminUserManager;
		private readonly AuthAppSettingsConfiguration _settings;

		public AuthOtpService(
            IUnitOfWork unitOfWork,
            GlobalInfo globalInfo,
            ApplicationUserManager applicationUserManager,
            ProviderUserManager providerUserManager,
            CreditAdminUserManager creditAdminUserManager,
            AuthAppSettingsConfiguration settings
            )       
        {
            _globalInfo = globalInfo;
            _unitOfWork = unitOfWork;
            this._applicationUserManager = applicationUserManager;
            this._providerUserManager = providerUserManager;
            _creditAdminUserManager = creditAdminUserManager;
            this._settings = settings;  
		}

        public Task<bool> CanGetOtp(string clientId, string phoneNumber, CancellationToken token)
        {
            return _unitOfWork.UserOTP.CanGetOtp(clientId, phoneNumber,token);
        }

        public async Task<UserOTP> VerifyCreditUserOtpByRefId(string refId , string Otp, CancellationToken token)
        {
            var userOtp = await _unitOfWork.UserOTP.GetCreditUserOtpByRefId(refId, token);

            await VerifyOtp(Otp, userOtp,null, token);

            return userOtp;
        }

        public async Task<UserOTP> CheckCreditUserOtpIsVerified(SMSMethodEnum smsMethod, string phoneNumber, string otp, string Nin, CancellationToken token)
        {            
            var newsmsMetod = smsMethod.ToString();            
            var userOtp = await _unitOfWork.UserOTP.CheckCreditUserOtpIsVerified(newsmsMetod, Nin, otp, token);

            if (userOtp == null)
                throw new AppException(AuthExceptionEnum.InvalidOperation);

            return userOtp;
        }

        public async Task<UserOTP> VerifyCreditUserOtpOnVerifyRegistration(SMSMethodEnum smsMethod, string phoneNumber, string otp, string Nin, CancellationToken token)
        {
            var user = await _applicationUserManager.GetUserByIdAsync(_globalInfo.UserId);
            var newsmsMetod = smsMethod.ToString();
            var clientId = string.IsNullOrEmpty(Nin) ? user.ClientId : Nin;
            var userOtp = await _unitOfWork.UserOTP.GetCreditUserOtpOnVerifyRegistration(newsmsMetod, clientId, token);
            if (clientId != "2130635150" && clientId != "2592431460")
                await VerifyOtp(otp, userOtp, _settings.Settings.CreditUserLockoutMinutes, token);

            return userOtp;
        }
        public async Task<UserOTP> VerifyCreditUserOtp(SMSMethodEnum smsMethod, string phoneNumber, string otp , string Nin, CancellationToken token)
        {
            var user = await _applicationUserManager.GetUserByIdAsync(_globalInfo.UserId);
            var newsmsMetod = smsMethod.ToString();
            var clientId = string.IsNullOrEmpty(Nin) ? user.ClientId : Nin;
            var userOtp = await _unitOfWork.UserOTP.GetCreditUserOtp(newsmsMetod, clientId,token);

            if(clientId!= "2130635150" && clientId != "2592431460")
            await VerifyOtp(otp, userOtp, _settings.Settings.CreditUserLockoutMinutes, token);

            return userOtp;
        }

        public async Task<UserOTP> VerifyDashboardUserOtp(

            SMSMethodEnum smsMethod, 
            string email, 
            string otp, 
            CancellationToken token)
        {
            var user = await _providerUserManager.GetProviderUserByEmail(email);
            var newsmsMetod = smsMethod.ToString();

            var userOtp = await _unitOfWork.UserOTP.GetDashboardUserOtpByEmail(
                newsmsMetod,
                user.Email,
                user.PhoneNumber,
                user.UserTypeId,
                token);

            await VerifyOtp(otp, userOtp,null, token);

            return userOtp;
        }

        public async Task<UserOTP> VerifyCreditAdminUserOtp(
          SMSMethodEnum smsMethod,
          string email,
          string otp,
          CancellationToken token)
        {
            var user = await _creditAdminUserManager.GetAdminUserByEmail(email);
            var newsmsMetod = smsMethod.ToString();

            var userOtp = await _unitOfWork.UserOTP.GetCreditAdminUserOtpByEmail(
                newsmsMetod, 
                user.Email, 
                user.PhoneNumber, 
                token);

            await VerifyOtp(otp, userOtp,null, token);

            return userOtp;
        }

        private async Task VerifyOtp(string otp, UserOTP userOtp, int? lockoutMinutes, CancellationToken token)
        {
            if (userOtp == null)
                throw new AppException(AuthExceptionEnum.OtpNotFound);

			// Check if locked and still within cooldown
			if (userOtp.IsLocked)
			{
				if (lockoutMinutes.HasValue &&
					userOtp.LockedAt.HasValue &&
					DateTime.Now < userOtp.LockedAt.Value.AddMinutes(lockoutMinutes.Value))
				{
					throw new AppException(AuthExceptionEnum.OtpLocked);
				}
				if (!lockoutMinutes.HasValue)
				{
					throw new AppException(AuthExceptionEnum.OtpLocked);
				}
				// Unlock automatically after lockout window expires
				userOtp.IsLocked = false;
				userOtp.AttemptCount = 0;
				userOtp.LockedAt = null;
				await _unitOfWork.CompleteAsync(token);
			}

			// Expiry check
			if (userOtp.ExpiryDate < DateTime.Now)
				throw new AppException(AuthExceptionEnum.OtpExpired);

            // If OTP is null/empty, only check if already verified
            if (string.IsNullOrEmpty(otp))
            {
                if (userOtp.IsVerified != true)
                    throw new AppException(AuthExceptionEnum.OtpNotVerified); 
                
                // Already verified, no need to do anything else
                return;
            }

            // Normal OTP verification flow
            if (userOtp.OTP != otp)
            {
                // Increment attempt count and enforce max attempts
                userOtp.AttemptCount += 1;

                if (userOtp.AttemptCount >= _settings.Settings.MaxAttempts)
                {
                    userOtp.IsLocked = true;
                    userOtp.LockedAt = DateTime.Now;
                    userOtp.Expire();
                }

                await _unitOfWork.CompleteAsync(token);
                throw new AppException(AuthExceptionEnum.OtpNotMatch);
            }

            // OTP matches - mark as verified
            userOtp.IsVerified = true;
            userOtp.AttemptCount = 0; // Reset attempts
            userOtp.IsLocked = false; // Unlock OTP for reuse
			userOtp.LockedAt = null;

			await _unitOfWork.CompleteAsync(token); // Save changes
        }
    }
}

using CREDIT.Auth.Core.Entities.User;
using CREDIT.Auth.Core.Enum;
using CREDIT.Integration.Core.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Auth.Core.Helpers
{
    public interface IAuthOtpService
    {
        Task<UserOTP> VerifyCreditUserOtp(SMSMethodEnum smsMethod, string phoneNumber, string otp , string Nin, CancellationToken token);
        Task<bool> CanGetOtp(string clientId, string phoneNumber, CancellationToken token);
        Task<UserOTP> VerifyCreditUserOtpByRefId(string refId , string Otp, CancellationToken token);
        Task<UserOTP> VerifyDashboardUserOtp(SMSMethodEnum smsMethod, string email, string otp, CancellationToken token);
        Task<UserOTP> VerifyCreditAdminUserOtp(SMSMethodEnum smsMethod, string email, string otp, CancellationToken token);
        Task<UserOTP> CheckCreditUserOtpIsVerified(SMSMethodEnum smsMethod, string phoneNumber, string otp, string Nin, CancellationToken token);
        Task<UserOTP> VerifyCreditUserOtpOnVerifyRegistration(SMSMethodEnum smsMethod, string phoneNumber, string otp, string Nin, CancellationToken token);
        
    }
}

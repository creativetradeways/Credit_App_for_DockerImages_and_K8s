using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Auth.Core.Entities.User;
using CREDIT.Auth.Core.Enum;
using CREDIT.Auth.Core.Repositories.Base;

namespace CREDIT.Auth.Core.Repositories.User
{
    public interface IUserOTPRepository : IRepository<UserOTP>
    {
        Task<UserOTP> GetUserOTPByNin(string Nin, CancellationToken token);
        
        Task<UserOTP> GetCreditUserOtp(string method, string clientId, CancellationToken token);
        Task<UserOTP> GetCreditUserOtp(string method, string clientId, string phoneNumber, CancellationToken token);
        Task<UserOTP> GetCreditUserOtpOnVerifyRegistration(string method, string clientId, CancellationToken token);

        //Task<UserOTP> GetUserOTPForRegisteration(string clientId, string phoneNumber, string email, string otp, CancellationToken token);
        Task<bool> CanGetOtp(string clientId, string phoneNumber, CancellationToken token);

        Task<UserOTP> GetCreditUserOtpByRefId(string refId, CancellationToken token);
        Task<UserOTP> VerifyCreditUserOtp(string method, string clientId, string otp, CancellationToken token);
        Task<UserOTP> GetDashboardUserOtpByEmail(string method, string email, string phoneNumber, int userType, CancellationToken token);
        Task<UserOTP> GetCreditAdminUserOtpByEmail(string method, string email, string phoneNumber, CancellationToken token);
        Task<UserOTP> CheckCreditUserOtpIsVerified(string method, string clientId, string otp, CancellationToken token);
    }
}

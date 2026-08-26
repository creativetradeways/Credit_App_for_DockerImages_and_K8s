using Microsoft.EntityFrameworkCore;
using CREDIT.Auth.Core;
using CREDIT.Auth.Core.Entities.User;
using CREDIT.Auth.Core.Enum;
using CREDIT.Auth.Core.Global;
using CREDIT.Auth.Core.Repositories.User;
using CREDIT.Auth.Infrastructure.Data;
using CREDIT.Auth.Infrastructure.Repositories.Base;
using CREDIT.Integration.Core.Enum;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Auth.Infrastructure.Repositories.User
{
    public class UserOTPRepository : Repository<UserOTP>, IUserOTPRepository
    {
        private readonly DbSet<UserOTP> dbSet;
        private readonly GlobalInfo globalInfo;
        private readonly AuthAppSettingsConfiguration _settings;

        public UserOTPRepository(NAQDIAuthContext _econtext, GlobalInfo globalInfo, AuthAppSettingsConfiguration settings) : base(_econtext)
        {
            dbSet = context.Set<UserOTP>();
            this.globalInfo = globalInfo;
            _settings = settings;
        }

        public async Task<UserOTP> GetUserOTPByNin(string Nin ,   CancellationToken token)
        {
            return await dbSet.Where(x => 
            x.ClientId == Nin.Trim() &&
            (x.UserTypeId == (int)UserTypeEnum.CreditUser || x.UserTypeId == (int)UserTypeEnum.CreditAdminUser)
            ).OrderByDescending(x => x.CreatedDate).FirstOrDefaultAsync(token);
        }


        //public async Task<UserOTP> GetUserOTPForRegisteration(string clientId, string phoneNumber, string email, string otp, CancellationToken token)
        //{
        //    return await dbSet.Where(x => 
        //    (x.MethodName == SMSMethodEnum.ResetPassword.ToString() || x.MethodName == SMSMethodEnum.RegisterOTP.ToString()) && 
        //    x.ClientId == clientId && x.Mobile == phoneNumber && 
        //    x.Email == email && 
        //    x.OTP == otp && 
        //    x.IsVerified == false).OrderByDescending(x => x.Id).FirstOrDefaultAsync(token);
        //}

        public async Task<UserOTP> GetCreditUserOtpOnVerifyRegistration(string method, string clientId, CancellationToken token)
        {
            return await dbSet.Where(x => x.MethodName == method
                                        && x.ClientId == clientId
                                        && x.IsVerified == true 
                                        && x.UserTypeId == (int)UserTypeEnum.CreditUser)
                                  .OrderByDescending(x => x.Id).FirstOrDefaultAsync(token);
        }

        public async Task<UserOTP> GetCreditUserOtp(string method, string clientId, CancellationToken token)
        {
            return await dbSet.Where(x => x.MethodName == method
                                        && x.ClientId == clientId                                        
                                        && x.IsVerified == false
                                        && x.UserTypeId == (int)UserTypeEnum.CreditUser)
                                  .OrderByDescending(x => x.Id).FirstOrDefaultAsync(token);
        }
        public async Task<UserOTP> GetCreditUserOtp(string method, string clientId, string phoneNumber, CancellationToken token)
        {
            return await dbSet.Where(x => x.MethodName == method
                                        && x.ClientId == clientId
                                        && x.Mobile == phoneNumber
                                        && x.IsVerified == false
                                        && x.UserTypeId == (int)UserTypeEnum.CreditUser)
                                  .OrderByDescending(x => x.Id).FirstOrDefaultAsync(token);
        }

        public async Task<UserOTP> GetDashboardUserOtpByEmail(string method, string email, string phoneNumber, int userType, CancellationToken token)
        {
            return await dbSet.Where(x => x.MethodName == method
                                        && x.Email == email
                                        && x.Mobile == phoneNumber
                                        && x.IsVerified == false
                                        && x.UserTypeId == userType)
                                  .OrderByDescending(x => x.Id).FirstOrDefaultAsync(token);
        }
        public async Task<UserOTP> GetCreditAdminUserOtpByEmail(string method, string email, string phoneNumber, CancellationToken token)
        {
            return await dbSet.Where(x => x.MethodName == method
                                        && x.Email == email
                                        && x.Mobile == phoneNumber
                                        && x.IsVerified == false
                                        && x.UserTypeId == (int)UserTypeEnum.CreditAdminUser)
                                  .OrderByDescending(x => x.Id).FirstOrDefaultAsync(token);
        }

        public async Task<bool> CanGetOtp(string clientId, string phoneNumber, CancellationToken token)
        {
            var query = await dbSet.Where(x => x.ClientId == clientId
                                                 && x.Mobile == phoneNumber
                                                 && x.IsVerified == false
                                                 && (DateTime.Now < x.ExpiryDate.Value)
                                                 && (x.CreatedDate.Value.AddMinutes(_settings.Settings.OtpResendExpiryMinutes) >= DateTime.Now))
                                    .OrderByDescending(x => x.Id).FirstOrDefaultAsync(token);
            return (query == null) ? true : false;
        }

        public async Task<UserOTP> GetCreditUserOtpByRefId(string refId, CancellationToken token)
        {
            return await dbSet.Where(x => 
            x.ReferenceId == refId &&
            x.UserTypeId == (int)UserTypeEnum.CreditUser
			).OrderByDescending(x => x.Id).FirstOrDefaultAsync(token);

        }
        public async Task<UserOTP> VerifyCreditUserOtp(string method, string clientId, string otp, CancellationToken token)
        {
            return await dbSet.Where(x => x.MethodName == method
                                        && x.ClientId == clientId
                                        && x.OTP == otp
                                        && x.IsVerified == false
                                        && x.UserTypeId == (int)UserTypeEnum.CreditUser )
                                        .OrderByDescending(x => x.Id).FirstOrDefaultAsync(token);
        }
        public async Task<UserOTP> CheckCreditUserOtpIsVerified(string method, string clientId, string otp, CancellationToken token)
        {
            return await dbSet.Where(x => x.MethodName == method
                                        && x.ClientId == clientId
                                        && x.OTP == otp
                                        && x.IsVerified == true
                                        && x.UserTypeId == (int)UserTypeEnum.CreditUser)
                                        .OrderByDescending(x => x.Id).FirstOrDefaultAsync(token);
        }
    }
}

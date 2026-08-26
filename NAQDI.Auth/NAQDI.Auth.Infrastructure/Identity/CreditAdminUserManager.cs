using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using CREDIT.Auth.Core.Entities.Identity;
using CREDIT.Auth.Core.Global;
using CREDIT.Auth.Infrastructure.Data;
using CREDIT.Auth.Infrastructure.Migrations;
using CREDIT.Auth.Core.Enum;
using System.Linq.Expressions;

namespace CREDIT.Auth.Infrastructure.Identity
{
    public class CreditAdminUserManager : UserManager<ApplicationUser<string>>, ICreditAdminUserManager
    {
        public UserStore<ApplicationUser<string>, ApplicationRole<string>, NAQDIAuthContext, string, IdentityUserClaim<string>
            , IdentityUserRole<string>, IdentityUserLogin<string>, IdentityUserToken<string>
            , IdentityRoleClaim<string>>
            _store;
        private readonly GlobalInfo globalInfo;

        public CreditAdminUserManager(IUserStore<ApplicationUser<string>> store, GlobalInfo globalInfo, IOptions<IdentityOptions> optionsAccessor, IPasswordHasher<ApplicationUser<string>> passwordHasher, IEnumerable<IUserValidator<ApplicationUser<string>>> userValidators, IEnumerable<IPasswordValidator<ApplicationUser<string>>> passwordValidators, ILookupNormalizer keyNormalizer, IdentityErrorDescriber errors, IServiceProvider services, ILogger<UserManager<ApplicationUser<string>>> logger) : base(store, optionsAccessor, passwordHasher, userValidators, passwordValidators, keyNormalizer, errors, services, logger)
        {
            //this.globalInfo = globalInfo;
        }

        private NAQDIAuthContext GetContext()
        {
            _store = (UserStore<ApplicationUser<string>, ApplicationRole<string>, NAQDIAuthContext, string, IdentityUserClaim<string>,
                    IdentityUserRole<string>, IdentityUserLogin<string>, IdentityUserToken<string>, IdentityRoleClaim<string>>)Store;

            var context = _store.Context;
            return context;
        }

        public async Task<ApplicationUser<string>> GetAdminUserById(string id)
        {
            var context = GetContext();
            var baseQuery = context.Users.Where(CreditAdminUserFilterCondition());

            return await baseQuery.Where(x =>
                x.Id == id).FirstOrDefaultAsync();
        }

        public async Task<ApplicationUser<string>> GetAdminUser(string email, string phone)
        {
            var context = GetContext();
            var baseQuery = context.Users.Where(CreditAdminUserFilterCondition());

            return await baseQuery.Where(x =>
                x.Email == email && 
                x.PhoneNumber == phone).FirstOrDefaultAsync();
        }

        public async Task<ApplicationUser<string>> GetAdminUserByEmail(string email)
        {
            var context = GetContext();
            var baseQuery = context.Users;//.Where(CreditAdminUserFilterCondition());

            return await baseQuery.Where(x => x.Email == email).FirstOrDefaultAsync();
        }

        private Expression<Func<ApplicationUser<string>, bool>> CreditAdminUserFilterCondition()
        {
            return e => 
            e.UserTypeId == (int)UserTypeEnum.CreditAdminUser
            && e.ProviderId == null;
        }
    }
}

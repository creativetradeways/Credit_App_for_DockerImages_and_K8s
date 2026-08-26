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
using Microsoft.AspNetCore.Components.Web;
using System.Linq.Dynamic.Core;

namespace CREDIT.Auth.Infrastructure.Identity
{
    public class ApplicationUserManager : UserManager<ApplicationUser<string>>, IApplicationUserManager
    {
        public UserStore<ApplicationUser<string>, ApplicationRole<string>, NAQDIAuthContext, string, IdentityUserClaim<string>
            , IdentityUserRole<string>, IdentityUserLogin<string>, IdentityUserToken<string>
            , IdentityRoleClaim<string>>
            _store;
        private readonly GlobalInfo globalInfo;

        public ApplicationUserManager(IUserStore<ApplicationUser<string>> store, GlobalInfo globalInfo, IOptions<IdentityOptions> optionsAccessor, IPasswordHasher<ApplicationUser<string>> passwordHasher, IEnumerable<IUserValidator<ApplicationUser<string>>> userValidators, IEnumerable<IPasswordValidator<ApplicationUser<string>>> passwordValidators, ILookupNormalizer keyNormalizer, IdentityErrorDescriber errors, IServiceProvider services, ILogger<UserManager<ApplicationUser<string>>> logger) : base(store, optionsAccessor, passwordHasher, userValidators, passwordValidators, keyNormalizer, errors, services, logger)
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


        public async Task<ApplicationUser<string>> FindByAnyAsync(string name, int userType)
        {
            var context = GetContext();
            var baseQuery = context.Users.Where(CreditUserFilterCondition());

            return await baseQuery.Where(x =>
            x.NormalizedUserName == name.ToUpper() || x.NormalizedEmail == name.ToUpper() ).FirstOrDefaultAsync();
        }
        public async Task<ApplicationUser<string>> GetUserByIdAsync(string Id)
        {
            var context = GetContext();
            var baseQuery = context.Users.Where(CreditUserFilterCondition());

            return await baseQuery.Where(x => x.Id == Id).FirstOrDefaultAsync();
        }

        public async Task<ApplicationUser<string>> GetUserByNin(string Nin)
        {
            var context = GetContext();
            var baseQuery = context.Users.Where(CreditUserFilterCondition());

            return await baseQuery.Where(x => x.ClientId == Nin.Trim()).FirstOrDefaultAsync();
        }
        public async Task<ApplicationUser<string>> GetUserByNinAndEmail(string Nin, string email, int userType)
        {
            var context = GetContext();
            var baseQuery = context.Users.Where(CreditUserFilterCondition());

            return await baseQuery.Where(x => 
            x.ClientId == Nin.Trim() && 
            x.Email == email.Trim()).FirstOrDefaultAsync();
        }
        public async Task<bool> UserIsExist(string Id, int userType)
        {
            var context = GetContext();
            var baseQuery = context.Users.Where(CreditUserFilterCondition());

            return await baseQuery.AnyAsync(x => x.Id == Id );
        }
        public async Task<string> GetUserNameByIdAsync(string Id, int userType)
        {
            var context = GetContext();
            var baseQuery = context.Users.Where(CreditUserFilterCondition());

            var user = await baseQuery.Where(x => x.Id == Id).FirstOrDefaultAsync();
            return user?.UserName;
        }

        public async Task<ApplicationUser<string>> GetUser(string email, string phone, string clientId, int userType)
        {
            var context = GetContext();
            var baseQuery = context.Users;//.Where(CreditUserFilterCondition());

            return await baseQuery.Where(x => x.Email == email || x.PhoneNumber == phone || x.ClientId == clientId).FirstOrDefaultAsync();
        }
        public async Task<ApplicationUser<string>> GetUserByEmail(string email, int userType)
        {
            var context = GetContext();
            var baseQuery = context.Users.Where(CreditUserFilterCondition());

            return await baseQuery.Where(x => x.Email == email).FirstOrDefaultAsync();
        }

        public async Task<ApplicationUser<string>> GetUserByPhone(string phone, int userType)
        {
            var context = GetContext();
            var baseQuery = context.Users.Where(CreditUserFilterCondition());

            return await baseQuery.Where(x=> x.PhoneNumber == phone).FirstOrDefaultAsync();
        }

        private Expression<Func<ApplicationUser<string>, bool>> CreditUserFilterCondition()
        {            
            return e => e.UserTypeId == (int)UserTypeEnum.CreditUser && e.ProviderId == null;
        }



    }
}

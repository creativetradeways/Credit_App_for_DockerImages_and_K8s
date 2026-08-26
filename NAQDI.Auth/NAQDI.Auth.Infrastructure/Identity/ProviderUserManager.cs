using CREDIT.Auth.Core.Entities.Identity;
using CREDIT.Auth.Core.Enum;
using CREDIT.Auth.Core.Global;
using CREDIT.Auth.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace CREDIT.Auth.Infrastructure.Identity
{
    public class ProviderUserManager : UserManager<ApplicationUser<string>>, IProviderUserManager
    {
        public UserStore<ApplicationUser<string>, ApplicationRole<string>, NAQDIAuthContext, string, IdentityUserClaim<string>
            , IdentityUserRole<string>, IdentityUserLogin<string>, IdentityUserToken<string>
            , IdentityRoleClaim<string>>
            _store;
        private readonly GlobalInfo globalInfo;

        public ProviderUserManager(IUserStore<ApplicationUser<string>> store, GlobalInfo globalInfo, IOptions<IdentityOptions> optionsAccessor, IPasswordHasher<ApplicationUser<string>> passwordHasher, IEnumerable<IUserValidator<ApplicationUser<string>>> userValidators, IEnumerable<IPasswordValidator<ApplicationUser<string>>> passwordValidators, ILookupNormalizer keyNormalizer, IdentityErrorDescriber errors, IServiceProvider services, ILogger<UserManager<ApplicationUser<string>>> logger) : base(store, optionsAccessor, passwordHasher, userValidators, passwordValidators, keyNormalizer, errors, services, logger)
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

        public async Task<IEnumerable<ApplicationUser<string>>> GetProviderUsers(long providerId)
        {
            var context = GetContext();
            var baseQuery = context.Users;//.Where(ProviderUserFilterCondition());

            return await baseQuery.Where(x => x.ProviderId == providerId).ToListAsync();
        }
		public async Task<IEnumerable<ApplicationUser<string>>> GetDashboardProviderUsers(long providerId)
		{
			var context = GetContext();
			var baseQuery = context.Users.Where(ProviderUserFilterCondition());

			return await baseQuery.Where(x => x.ProviderId == providerId).ToListAsync();
		}
	

        public IQueryable<ApplicationUser<string>> GetDashboardProviderUsersExceptAdmin(long providerId)
        {
            var context = GetContext();
            return context.Users
                .Where(DashboardProviderUserFilterCondition())
                .Where(x => x.ProviderId == providerId);
        }

        public IQueryable<ApplicationUser<string>> GetProviderUsersBaseQuery(long providerId)
		{
			var context = GetContext();
			return context.Users
				.Where(ProviderUserFilterCondition())
				.Where(x => x.ProviderId == providerId);
		}

		public async Task<ApplicationUser<string>> GetProviderUserByEmail(string email)
        {
            var context = GetContext();
            var baseQuery = context.Users;//.Where(ProviderUserFilterCondition());

            return await baseQuery.Where(x => x.Email == email).FirstOrDefaultAsync();
        }
		public async Task<ApplicationUser<string>> GetProviderUserByUserId(string userId)
		{
			var context = GetContext();
			var baseQuery = context.Users;

			return await baseQuery.Where(x => x.Id == userId).FirstOrDefaultAsync();
		}

		private Expression<Func<ApplicationUser<string>, bool>> ProviderUserFilterCondition()
        {
            return e => 
            (e.UserTypeId == (int)UserTypeEnum.ProviderAdminUser || e.UserTypeId == (int)UserTypeEnum.ProviderUser || e.UserTypeId== (int)UserTypeEnum.ProviderSalesEmployeeUser||e.UserTypeId== (int)UserTypeEnum.ProviderSalesManagerUser)
            && e.ProviderId != null;
        }
		private Expression<Func<ApplicationUser<string>, bool>> DashboardProviderUserFilterCondition()
        {
            return e => 
            (e.UserTypeId == (int)UserTypeEnum.ProviderUser || e.UserTypeId == (int)UserTypeEnum.ProviderSalesEmployeeUser)
            && e.ProviderId != null;
        }
	}
}

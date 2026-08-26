using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using CREDIT.Auth.Core.Entities.Identity;
using CREDIT.Auth.Infrastructure.Identity;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Auth.Infrastructure.Identity
{
    public class ApplicationSignInManager : SignInManager<ApplicationUser<string>>
    {

        SignInManager<ApplicationUser<string>> signInManager;
        UserManager<ApplicationUser<string>> userManager;

        public ApplicationSignInManager(
            UserManager<ApplicationUser<string>> userManager,
            SignInManager<ApplicationUser<string>> signInManager,
            IHttpContextAccessor contextAccessor,
            IUserClaimsPrincipalFactory<ApplicationUser<string>> claimsFactory,
            IOptions<IdentityOptions> optionsAccessor,
            ILogger<SignInManager<ApplicationUser<string>>> logger,
            IAuthenticationSchemeProvider schemeProvider,
            IUserConfirmation<ApplicationUser<string>> userConfirmation
            )
            : base(userManager, contextAccessor, claimsFactory, optionsAccessor, logger, schemeProvider ,userConfirmation)
        {
            this.userManager = userManager ?? throw new ArgumentNullException(nameof(userManager));
            this.signInManager = signInManager ?? throw new ArgumentNullException(nameof(signInManager));

            contextAccessor = contextAccessor ?? throw new ArgumentNullException(nameof(contextAccessor));
            //_context = context ?? throw new ArgumentNullException(nameof(context));
        }
  

        public async Task<bool> SignInAsync(string email, string password)
        {
            var target = await userManager.FindByEmailAsync(email);
            if (target == null)
            {
                return false;
            }
            var result = await signInManager.PasswordSignInAsync(target, password, false, false);
            return result.Succeeded;
        }
        public async Task SignOutAsync()
        {
            await signInManager.SignOutAsync();
        }
    }
}
